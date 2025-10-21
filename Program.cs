//namespace ReportsManagement
//{
//    internal static class Program
//    {
//        /// <summary>
//        ///  The main entry point for the application.
//        /// </summary>
//        [STAThread]
//        static void Main()
//        {
//            // To customize application configuration such as set high DPI settings or default font,
//            // see https://aka.ms/applicationconfiguration.
//            ApplicationConfiguration.Initialize();
//            Application.Run(new Forms.LoginForm());
//        }
//    }
//}

        //For Single Exe Publish
//dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile = true - p:IncludeNativeLibrariesForSelfExtract = true - p:EnableCompressionInSingleFile = true

using System;
using System.Windows.Forms;
using ReportsManagement.Data;
using System.Linq;
using ReportsManagement.Forms;
using ReportsManagement.Models;

namespace ReportsManagement
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    static class Program
    {
        public static IConfiguration Configuration { get; private set; }

        [STAThread]
        static void Main()
        {
            // Initialize configuration first
            InitializeConfiguration();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // INITIALIZE DATABASE BEFORE STARTING APPLICATION
            InitializeDatabase();

            // Start with login form
            Application.Run(new LoginForm());
        }

        static void InitializeConfiguration()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        static void InitializeDatabase()
        {
            try
            {
                // Get connection string from configuration
                var connectionString = Configuration.GetConnectionString("RepoDbContext");

                var optionsBuilder = new DbContextOptionsBuilder<RepoDbContext>();
                optionsBuilder.UseSqlServer(connectionString);

                using (var context = new RepoDbContext(optionsBuilder.Options))
                {
                    // This will create database and tables if they don't exist
                    context.Database.EnsureCreated();

                    // Check if we need to create default admin user
                    if (!context.Users.Any())
                    {
                        CreateDefaultAdmin(context);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}\n\n" +
                               "Please ensure:\n" +
                               "1. SQL Server is installed\n" +
                               "2. SQL Server is running\n" +
                               "3. Connection string in appsettings.json is correct",
                               "Database Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }

        static void CreateDefaultAdmin(RepoDbContext context)
        {
            try
            {
                // Create default admin user with password "admin123"
                byte[] salt = new byte[16];
                using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }

                using var pkbdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(
                    "admin123",
                    salt,
                    100_000,
                    System.Security.Cryptography.HashAlgorithmName.SHA256);

                byte[] hash = pkbdf2.GetBytes(32);

                var adminUser = new User
                {
                    UserName = "admin",
                    Email = "admin@company.com",
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                context.SaveChanges();

                MessageBox.Show("Default admin user created:\nUsername: admin\nPassword: admin123",
                              "First Time Setup",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create default admin user: {ex.Message}",
                              "Warning",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
            }
        }
    }
}
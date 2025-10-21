using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReportsManagement.Models;

namespace ReportsManagement.ExternalServicesAPI_s
{
    public static class UserSession
    {
        public static int CurrentUserId { get; set; }
        public static string CurrentUsername { get; set; } = string.Empty;
        public static bool IsLoggedIn => CurrentUserId > 0;

        public static void Login(User user)
        {
            CurrentUserId = user.Id;
            CurrentUsername = user.UserName;
        }

        public static void Logout()
        {
            CurrentUserId = 0;
            CurrentUsername = string.Empty;
        }
    }
}

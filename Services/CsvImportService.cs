using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ReportsManagement.Models;
using ReportsManagement.Data;

namespace ReportsManagement.Services
{
    public class CsvImportService
    {
        public class ImportResult
        {
            public bool Success { get; set; }
            public int RecordsImported { get; set; }
            public int RecordsFailed { get; set; }
            public List<string> Errors { get; set; } = new List<string>();
            public List<string> Warnings { get; set; } = new List<string>();
        }

        public ImportResult ImportFromCsv(string filePath, int currentUserId)
        {
            var result = new ImportResult();

            try
            {
                using (var dbContext = new RepoDbContext())
                {
                    var lines = File.ReadAllLines(filePath);

                    if (lines.Length < 2)
                    {
                        result.Errors.Add("CSV file must contain at least a header row and one data row.");
                        result.Success = false;
                        return result;
                    }

                    // Validate column headers
                    var headerValidation = ValidateHeaders(lines[0]);
                    if (!headerValidation.IsValid)
                    {
                        result.Errors.AddRange(headerValidation.Errors);
                        result.Success = false;
                        return result;
                    }

                    // Process data rows (skip header row)
                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i]))
                            continue;

                        try
                        {
                            var report = ParseCsvLine(lines[i], i + 1, currentUserId);

                            if (report != null)
                            {
                                dbContext.Reports.Add(report);
                                result.RecordsImported++;
                            }
                            else
                            {
                                result.RecordsFailed++;
                            }
                        }
                        catch (Exception ex)
                        {
                            result.RecordsFailed++;
                            result.Warnings.Add($"Line {i + 1}: {ex.Message}");
                        }
                    }

                    if (result.RecordsImported > 0)
                    {
                        dbContext.SaveChanges();
                        result.Success = true;
                    }
                    else
                    {
                        result.Errors.Add("No valid records found to import.");
                        result.Success = false;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Import failed: {ex.Message}");
                result.Success = false;
            }

            return result;
        }

        private Report ParseCsvLine(string csvLine, int lineNumber, int currentUserId)
        {
            var fields = ParseCsvFields(csvLine);

            if (fields.Length < 6) // Minimum required fields
                throw new Exception("Insufficient data fields");

            // Required fields validation
            var equipmentName = fields.Length > 1 ? fields[1].Trim() : "";
            var clientName = fields.Length > 5 ? fields[5].Trim() : "";

            if (string.IsNullOrWhiteSpace(equipmentName))
                throw new Exception("Equipment Name is required");
            if (string.IsNullOrWhiteSpace(clientName))
                throw new Exception("Client Name is required");

            var report = new Report
            {
                InstallationDate = ParseDate(fields.Length > 0 ? fields[0] : null, "Installation Date"),
                DeviceEquipmentName = equipmentName,
                ManufacturerSno = fields.Length > 2 ? fields[2].Trim() : null,
                ManufacturerName = fields.Length > 3 ? fields[3].Trim() : null,
                Model = fields.Length > 4 ? fields[4].Trim() : null,
                ClientName = clientName,
                ClientAddress = fields.Length > 6 ? fields[6].Trim() : null,
                ClientContact = fields.Length > 7 ? fields[7].Trim() : null,
                WarrantyEndDate = ParseDate(fields.Length > 8 ? fields[8] : null, "Warranty End Date"),
                Ppm = ParsePPM(fields.Length > 9 ? fields[9] : null),
                CreatedAt = DateTime.UtcNow,
                UserId = currentUserId
            };

            // Additional validation
            ValidateReport(report);

            return report;
        }

        private string[] ParseCsvFields(string csvLine)
        {
            var fields = new List<string>();
            var currentField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < csvLine.Length; i++)
            {
                char c = csvLine[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }

            // Add the last field
            fields.Add(currentField.ToString());

            return fields.ToArray();
        }

        private DateTime ParseDate(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DateTime.MinValue;

            // Try different date formats
            if (DateTime.TryParse(value, out var parsedDate))
                return parsedDate;

            // Try specific format dd-MM-yyyy
            if (DateTime.TryParseExact(value, "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate))
                return parsedDate;

            throw new Exception($"Invalid date format for {fieldName}: '{value}'");
        }

        private int? ParsePPM(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            // Handle numeric values
            if (int.TryParse(value, out int numericValue))
            {
                return numericValue == 1 || numericValue == 2 ? numericValue : null;
            }

            // Handle text values
            value = value.ToLower();
            if (value.Contains("6") || value.Contains("six"))
                return 1;
            if (value.Contains("12") || value.Contains("twelve"))
                return 2;

            return null;
        }

        private void ValidateReport(Report report)
        {
            // Validate installation date is not in future (optional)
            if (report.InstallationDate > DateTime.Now)
                throw new Exception("Installation date cannot be in the future");

            // Validate warranty duration logic
            if (report.WarrantyEndDate < report.InstallationDate)
                throw new Exception("Warranty end date cannot be before installation date");

            // Validate string lengths
            if (report.DeviceEquipmentName.Length > 200)
                throw new Exception("Equipment name too long (max 200 characters)");
            if (report.ClientName.Length > 200)
                throw new Exception("Client name too long (max 200 characters)");
            if (report.ManufacturerSno?.Length > 100)
                throw new Exception("Manufacturer S/N too long (max 100 characters)");
            if (report.ManufacturerName?.Length > 100)
                throw new Exception("Manufacturer name too long (max 100 characters)");
            if (report.Model?.Length > 100)
                throw new Exception("Model too long (max 100 characters)");
            if (report.ClientAddress?.Length > 500)
                throw new Exception("Client address too long (max 500 characters)");
            if (report.ClientContact?.Length > 100)
                throw new Exception("Client contact too long (max 100 characters)");
        }

        private HeaderValidationResult ValidateHeaders(string headerLine)
        {
            var result = new HeaderValidationResult();
            var headers = ParseCsvFields(headerLine);
            var expectedHeaders = new[]
            {
                "Installation Date",
                "Equipment Name",
                "Manufacturer S/N",
                "Manufacturer Name",
                "Model",
                "Client Name",
                "Client Address",
                "Client Contact",
                "Warranty End Date",
                "PPM Frequency"
            };

            for (int i = 0; i < expectedHeaders.Length; i++)
            {
                var header = i < headers.Length ? headers[i].Trim('"').Trim() : "";
                var expected = expectedHeaders[i];

                if (string.IsNullOrWhiteSpace(header) || !header.Equals(expected, StringComparison.OrdinalIgnoreCase))
                {
                    result.Errors.Add($"Column {i + 1}: Expected '{expected}', found '{header}'");
                }
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        public void CreateCsvTemplate(string filePath)
        {
            var csvContent = new StringBuilder();
            // Header
            csvContent.AppendLine("Installation Date,Equipment Name,Manufacturer S/N,Manufacturer Name,Model,Client Name,Client Address,Client Contact,Warranty End Date,PPM Frequency");
            File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);
        }
    }

    public class HeaderValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
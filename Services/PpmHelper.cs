using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportsManagement.ExternalServicesAPI_s
{
    public static class PpmHelper
    {
        public static readonly Dictionary<int, string> PPMOptions = new Dictionary<int, string>
    {
        { 1, "Every 6 Months" },
        { 2, "Every 12 Months" }
    };

        public static string GetPPMDisplayText(int? ppmValue)
        {
            if (ppmValue.HasValue && PPMOptions.ContainsKey(ppmValue.Value))
                return PPMOptions[ppmValue.Value];
            return "Not Set";
        }

        public static void InitializePPMComboBox(ComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("Select PPM Frequency");
            foreach (var option in PPMOptions)
            {
                comboBox.Items.Add(option.Value);
            }
            comboBox.SelectedIndex = 0;
        }

        public static int? GetPPMValueFromComboBox(ComboBox comboBox)
        {
            if (comboBox.SelectedIndex <= 0)
                return null;

            string selectedText = comboBox.SelectedItem.ToString();
            var ppmOption = PPMOptions.FirstOrDefault(x => x.Value == selectedText);
            return ppmOption.Key;
        }

        // New method to calculate PPM dates
        public static List<DateTime> CalculatePPMDates(DateTime installationDate, DateTime? warrantyEndDate, int? ppmFrequency)
        {
            var ppmDates = new List<DateTime>();

            if (!warrantyEndDate.HasValue || !ppmFrequency.HasValue)
                return ppmDates;

            DateTime currentDate = installationDate;
            int monthsToAdd = ppmFrequency.Value == 1 ? 6 : 12;

            // Start from first PPM date (after installation)
            currentDate = currentDate.AddMonths(monthsToAdd);

            // Generate all PPM dates until warranty end
            while (currentDate <= warrantyEndDate.Value)
            {
                ppmDates.Add(currentDate);
                currentDate = currentDate.AddMonths(monthsToAdd);
            }

            return ppmDates;
        }

        //Method to format PPM dates for display
        //public static string FormatPPMDatesForDisplay(DateTime installationDate, DateTime? warrantyEndDate, int? ppmFrequency)
        //{
        //    if (!ppmFrequency.HasValue || !warrantyEndDate.HasValue)
        //        return "Not Scheduled";

        //    var ppmDates = CalculatePPMDates(installationDate, warrantyEndDate, ppmFrequency);

        //    if (ppmDates.Count == 0)
        //        return "No PPM Scheduled";

        //    // Format dates as "dd-MMM-yyyy" and join with commas
        //    return string.Join(", ", ppmDates.Select(d => d.ToString("dd-MMM-yyyy")));
        //}

        public static string FormatPPMDatesForDisplay(
            DateTime installationDate,
            DateTime? warrantyEndDate,
            int? ppmFrequency,
            int? filterYear = null,
            int? filterMonth = null)
        {
            if (!ppmFrequency.HasValue || !warrantyEndDate.HasValue)
                return "Not Scheduled";

            var ppmDates = CalculatePPMDates(installationDate, warrantyEndDate, ppmFrequency);

            // ✅ Strictly filter for the searched month/year only
            if (filterYear.HasValue && filterMonth.HasValue)
            {
                ppmDates = ppmDates
                    .Where(d => d.Year == filterYear.Value && d.Month == filterMonth.Value)
                    .ToList();
            }

            // ✅ If nothing matches that exact month/year
            if (ppmDates == null || ppmDates.Count == 0)
                return "No PPM Scheduled";

            // ✅ Only return the matching dates
            return string.Join(", ", ppmDates.Select(d => d.ToString("dd-MMM-yyyy")));
        }


        public static bool HasPPMInMonthYear(DateTime installationDate, DateTime? warrantyEndDate, int? ppmFrequency, int year, int month)
        {
            if (!warrantyEndDate.HasValue || !ppmFrequency.HasValue)
                return false;

            var ppmDates = CalculatePPMDates(installationDate, warrantyEndDate, ppmFrequency);
            return ppmDates.Any(date => date.Year == year && date.Month == month);
        }

        public static void SetPPMComboBoxValue(ComboBox comboBox, int ppmValue)
        {
            if (PPMOptions.ContainsKey(ppmValue))
            {
                string displayText = PPMOptions[ppmValue];
                for (int i = 0; i < comboBox.Items.Count; i++)
                {
                    if (comboBox.Items[i].ToString() == displayText)
                    {
                        comboBox.SelectedIndex = i;
                        return;
                    }
                }
            }
            comboBox.SelectedIndex = 0; // Default to "Select PPM Frequency"
        }

        public static bool IsPPMDueThisMonth(DateTime installationDate, DateTime? warrantyEndDate, int? ppmFrequency)
        {
            if (!warrantyEndDate.HasValue || !ppmFrequency.HasValue)
                return false;

            var currentDate = DateTime.Now;
            var currentYear = currentDate.Year;
            var currentMonth = currentDate.Month;

            var ppmDates = CalculatePPMDates(installationDate, warrantyEndDate, ppmFrequency);

            // Check if any PPM date falls in the current month
            return ppmDates.Any(ppmDate =>
                ppmDate.Year == currentYear &&
                ppmDate.Month == currentMonth &&
                ppmDate >= currentDate // Only future dates in current month
            );
        }

        // Method to check if PPM is overdue (past due in current month)
        public static bool IsPPMOverdue(DateTime installationDate, DateTime? warrantyEndDate, int? ppmFrequency)
        {
            if (!warrantyEndDate.HasValue || !ppmFrequency.HasValue)
                return false;

            var currentDate = DateTime.Now;
            var ppmDates = CalculatePPMDates(installationDate, warrantyEndDate, ppmFrequency);

            // Check if any PPM date has passed in the current month
            return ppmDates.Any(ppmDate =>
                ppmDate.Year == currentDate.Year &&
                ppmDate.Month == currentDate.Month &&
                ppmDate < currentDate && // Past dates
                ppmDate >= new DateTime(currentDate.Year, currentDate.Month, 1) // Within current month
            );
        }

        // Method to get next PPM due date
        public static DateTime? GetNextPPMDueDate(DateTime installationDate, DateTime? warrantyEndDate, int? ppmFrequency)
        {
            if (!warrantyEndDate.HasValue || !ppmFrequency.HasValue)
                return null;

            var currentDate = DateTime.Now;
            var ppmDates = CalculatePPMDates(installationDate, warrantyEndDate, ppmFrequency);

            return ppmDates.FirstOrDefault(ppmDate => ppmDate >= currentDate);
        }



    }



}

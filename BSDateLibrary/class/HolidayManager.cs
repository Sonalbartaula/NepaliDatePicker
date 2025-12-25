using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace BSDateLibrary
{
    /// <summary>
    /// Represents a company holiday
    /// </summary>
    public class Holiday
    {
        public int Id { get; set; }
        public string FiscalYear { get; set; }
        public string HolidayName { get; set; }
        public string StartDateBS { get; set; }
        public string EndDateBS { get; set; }
        public string StartDateAD { get; set; }
        public string EndDateAD { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Manages company holidays - CRUD operations
    /// </summary>
    public static class HolidayManager
    {
        /// <summary>
        /// Add a new holiday to the database
        /// </summary>
        public static bool AddHoliday(string fiscalYear, string holidayName,
            BsDate startDateBS, BsDate endDateBS)
        {
            try
            {
                // Convert BS dates to AD dates using EngDate property
                DateTime startDateAD = startDateBS.EngDate;
                DateTime endDateAD = endDateBS.EngDate;

                string query = @"
                    INSERT INTO CompanyHolidays 
                    (FiscalYear, HolidayName, StartDateBS, EndDateBS, StartDateAD, EndDateAD) 
                    VALUES 
                    (@FiscalYear, @HolidayName, @StartDateBS, @EndDateBS, @StartDateAD, @EndDateAD)";

                var parameters = new[]
                {
                    new SQLiteParameter("@FiscalYear", fiscalYear),
                    new SQLiteParameter("@HolidayName", holidayName),
                    new SQLiteParameter("@StartDateBS", startDateBS.ToString('/')),  // Format: YYYY/MM/DD
                    new SQLiteParameter("@EndDateBS", endDateBS.ToString('/')),      // Format: YYYY/MM/DD
                    new SQLiteParameter("@StartDateAD", startDateAD.ToString("yyyy-MM-dd")),
                    new SQLiteParameter("@EndDateAD", endDateAD.ToString("yyyy-MM-dd"))
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding holiday: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get all holidays for a specific fiscal year
        /// </summary>
        public static List<Holiday> GetHolidaysByFiscalYear(string fiscalYear)
        {
            try
            {
                string query = @"
                    SELECT * FROM CompanyHolidays 
                    WHERE FiscalYear = @FiscalYear 
                    ORDER BY StartDateAD";

                var parameters = new[]
                {
                    new SQLiteParameter("@FiscalYear", fiscalYear)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                return ConvertDataTableToHolidayList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting holidays: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get all holidays (all fiscal years)
        /// </summary>
        public static List<Holiday> GetAllHolidays()
        {
            try
            {
                string query = "SELECT * FROM CompanyHolidays ORDER BY StartDateAD";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                return ConvertDataTableToHolidayList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all holidays: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Check if a specific date (BS) is a holiday
        /// </summary>
        public static bool IsHoliday(BsDate date, out string holidayName)
        {
            holidayName = string.Empty;

            try
            {
                DateTime adDate = date.EngDate;
                string adDateStr = adDate.ToString("yyyy-MM-dd");

                string query = @"
                    SELECT HolidayName FROM CompanyHolidays 
                    WHERE @Date BETWEEN StartDateAD AND EndDateAD 
                    LIMIT 1";

                var parameters = new[]
                {
                    new SQLiteParameter("@Date", adDateStr)
                };

                object result = DatabaseHelper.ExecuteScalar(query, parameters);

                if (result != null && result != DBNull.Value)
                {
                    holidayName = result.ToString();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking holiday: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get holidays for a specific Nepali month and year
        /// </summary>
        public static List<Holiday> GetHolidaysForMonth(int year, int month)
        {
            try
            {
                string monthPattern = $"{year:0000}-{month:00}%";

                string query = @"
                    SELECT * FROM CompanyHolidays 
                    WHERE StartDateBS LIKE @MonthPattern 
                       OR EndDateBS LIKE @MonthPattern
                    ORDER BY StartDateBS";

                var parameters = new[]
                {
                    new SQLiteParameter("@MonthPattern", monthPattern)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                return ConvertDataTableToHolidayList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting holidays for month: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update an existing holiday
        /// </summary>
        public static bool UpdateHoliday(int id, string fiscalYear, string holidayName,
            BsDate startDateBS, BsDate endDateBS)
        {
            try
            {
                DateTime startDateAD = startDateBS.EngDate;
                DateTime endDateAD = endDateBS.EngDate;

                string query = @"
                    UPDATE CompanyHolidays 
                    SET FiscalYear = @FiscalYear, 
                        HolidayName = @HolidayName, 
                        StartDateBS = @StartDateBS, 
                        EndDateBS = @EndDateBS, 
                        StartDateAD = @StartDateAD, 
                        EndDateAD = @EndDateAD 
                    WHERE Id = @Id";

                var parameters = new[]
                {
                    new SQLiteParameter("@Id", id),
                    new SQLiteParameter("@FiscalYear", fiscalYear),
                    new SQLiteParameter("@HolidayName", holidayName),
                    new SQLiteParameter("@StartDateBS", startDateBS.ToString('/')),
                    new SQLiteParameter("@EndDateBS", endDateBS.ToString('/')),
                    new SQLiteParameter("@StartDateAD", startDateAD.ToString("yyyy-MM-dd")),
                    new SQLiteParameter("@EndDateAD", endDateAD.ToString("yyyy-MM-dd"))
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating holiday: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Delete a holiday
        /// </summary>
        public static bool DeleteHoliday(int id)
        {
            try
            {
                string query = "DELETE FROM CompanyHolidays WHERE Id = @Id";
                var parameters = new[]
                {
                    new SQLiteParameter("@Id", id)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting holiday: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get list of all fiscal years that have holidays
        /// </summary>
        public static List<string> GetFiscalYears()
        {
            try
            {
                string query = "SELECT DISTINCT FiscalYear FROM CompanyHolidays ORDER BY FiscalYear";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                List<string> fiscalYears = new List<string>();
                foreach (DataRow row in dt.Rows)
                {
                    fiscalYears.Add(row["FiscalYear"].ToString());
                }

                return fiscalYears;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting fiscal years: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Convert DataTable to List of Holiday objects
        /// </summary>
        private static List<Holiday> ConvertDataTableToHolidayList(DataTable dt)
        {
            List<Holiday> holidays = new List<Holiday>();

            foreach (DataRow row in dt.Rows)
            {
                holidays.Add(new Holiday
                {
                    Id = Convert.ToInt32(row["Id"]),
                    FiscalYear = row["FiscalYear"].ToString(),
                    HolidayName = row["HolidayName"].ToString(),
                    StartDateBS = row["StartDateBS"].ToString(),
                    EndDateBS = row["EndDateBS"].ToString(),
                    StartDateAD = row["StartDateAD"].ToString(),
                    EndDateAD = row["EndDateAD"].ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                });
            }

            return holidays;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Chanakya3.Data;

namespace Chanakya3.Services
{
    public class BillApprovalService
    {
        private readonly DBCntxClient _context;

        public BillApprovalService(DBCntxClient context)
        {
            _context = context;
        }

        // Selected Bill Table aur Month ke basis par dynamic data fetch karne ke liye
        public async Task<DataTable> GetBillsByMonthAsync(string tableName, string yearMonthStr)
        {
            // SQL Injection se bachne ke liye safe validation list (Whitelist)
            var allowedTables = new List<string>
            {
                "SKFBILL1Freeze",
                "SKFBILL2Freeze",
                "SKFBILL3BreakdownFreeze",
                "SKFBILL3SummFreeze"
            };

            if (!allowedTables.Contains(tableName))
            {
                throw new ArgumentException("Unauthorized table target.");
            }

            // Month parsing logic (e.g., "2026-06")
            DateTime startDate = DateTime.ParseExact(yearMonthStr, "yyyy-MM", CultureInfo.InvariantCulture);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1); // Month ki aakhiri date

            // NOTE: Agar aapki tables me Date column ka naam alag hai (like CreatedDate/EntryDate), 
            // toh use yahan badal dein. Abhi hum ise 'BillDate' maan kar chal rahe hain.
            string query = $@"SELECT * FROM [dbo].[{tableName}] 
                              WHERE [Month] >= @StartDate AND [Month] <= @EndDate";

            DataTable dt = new DataTable();

            // DbContext ke native connection string ko fetch karna
            string connectionString = _context.Database.GetConnectionString();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate.Date);
                    command.Parameters.AddWithValue("@EndDate", endDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59));

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        await connection.OpenAsync();
                        // Real columns metadata load karne ke liye FillSchema zaroori hai
                        adapter.FillSchema(dt, SchemaType.Source);
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // Record Approve ya Decline karne ke liye common method
        /* public async Task<bool> UpdateBillStatusAsync(string tableName, string recordId, string loginName)
         {
             var allowedTables = new List<string>
             {
                 "SKFBILL1Freeze",
                 "SKFBILL2Freeze",
                 "SKFBILL3BreakdownFreeze",
                 "SKFBILL3SummFreeze"
             };

             if (!allowedTables.Contains(tableName))
             {
                 throw new ArgumentException("Unauthorized table target.");
             }

             string keyColumnName = "Id"; // Default fallback

             // Dynamic key assignment based on table
             if (tableName.Equals("SKFBILL1Freeze", StringComparison.OrdinalIgnoreCase))
             {
                 keyColumnName = "ARCHIVEID";
             }
             else if (tableName.Contains("Breakdown", StringComparison.OrdinalIgnoreCase))
             {
                 keyColumnName = "BreakdownId";
             }
             else if (tableName.Contains("Freeze", StringComparison.OrdinalIgnoreCase))
             {
                 keyColumnName = "FreezeId";
             }

             // UPDATE Query: Status ki jagah ApproveBy aur ApprovedDt update ho rahe hain
             // SQL ka GETDATE() automatic server ki current date aur time save kar lega
             string query = $@"UPDATE [dbo].[{tableName}] 
                       SET [ApprovedBy] = @ApproveBy, 
                           [ApprovedDt] = GETDATE() 
                       WHERE [{keyColumnName}] = @RecordId";

             // Data Type Conversion (String to INT/BIGINT) for the RecordId
             object dbRecordId = recordId;
             if (int.TryParse(recordId, out int intId))
             {
                 dbRecordId = intId;
             }
             else if (long.TryParse(recordId, out long longId))
             {
                 dbRecordId = longId;
             }

             string connectionString = _context.Database.GetConnectionString();

             try
             {
                 using (SqlConnection connection = new SqlConnection(connectionString))
                 {
                     using (SqlCommand command = new SqlCommand(query, connection))
                     {
                         // Parameters binding
                         command.Parameters.AddWithValue("@ApproveBy", loginName);
                         command.Parameters.AddWithValue("@RecordId", dbRecordId);

                         await connection.OpenAsync();
                         int rowsAffected = await command.ExecuteNonQueryAsync();

                         Console.WriteLine($"Audit Update executed on {tableName}! Rows affected: {rowsAffected}");
                         return rowsAffected > 0;
                     }
                 }
             }
             catch (Exception ex)
             {
                 Console.WriteLine($"Database Error in UpdateBillStatusAsync: {ex.Message}");
                 return false;
             }
         }*/
        public async Task<bool> UpdateBillStatusAsync(string tableName, string recordId, string loginName, string status, string declineRemark = null)
        {
            var allowedTables = new List<string>
    {
        "SKFBILL1Freeze",
        "SKFBILL2Freeze",
        "SKFBILL3BreakdownFreeze",
        "SKFBILL3SummFreeze"
    };

            if (!allowedTables.Contains(tableName))
            {
                throw new ArgumentException("Unauthorized table target.");
            }

            string keyColumnName = "Id"; // Default fallback
            if (tableName.Equals("SKFBILL1Freeze", StringComparison.OrdinalIgnoreCase))
            {
                keyColumnName = "ARCHIVEID";
            }
            else if (tableName.Contains("Breakdown", StringComparison.OrdinalIgnoreCase))
            {
                keyColumnName = "BreakdownId";
            }
            else if (tableName.Contains("Freeze", StringComparison.OrdinalIgnoreCase))
            {
                keyColumnName = "FreezeId";
            }

            // UPDATE Query: Ab Status, ApproveBy, ApprovedDt aur DeclineRemark sab update honge
            string query = $@"UPDATE [dbo].[{tableName}] 
                      SET [Status] = @Status,
                          [ApprovedBy] = @ApproveBy, 
                          [ApprovedDt] = GETDATE(),
                          [DeclineRemark] = @DeclineRemark
                      WHERE [{keyColumnName}] = @RecordId";

            object dbRecordId = recordId;
            if (int.TryParse(recordId, out int intId)) { dbRecordId = intId; }
            else if (long.TryParse(recordId, out long longId)) { dbRecordId = longId; }

            string connectionString = _context.Database.GetConnectionString();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (status=="Approved")
                        {
                            command.Parameters.AddWithValue("@Status", 1);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@Status", 2);
                        }
                        command.Parameters.AddWithValue("@ApproveBy", loginName);
                        // Agar remark null hai toh DBNull.Value bhejenge database me
                        command.Parameters.AddWithValue("@DeclineRemark", (object)declineRemark ?? DBNull.Value);
                        command.Parameters.AddWithValue("@RecordId", dbRecordId);

                        await connection.OpenAsync();
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Error: {ex.Message}");
                return false;
            }
        }
    }
}
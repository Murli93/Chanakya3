using Chanakya3.Data;
using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;

public class ReportService
{
    private readonly DBCntxClient _context;

    public ReportService(DBCntxClient context)
    {
        _context = context;
    }

    public async Task<byte[]> GenerateExcelReport(string reportType, string month)
    {
        DataSet ds = new DataSet();
        var connection = _context.Database.GetDbConnection();

        try
        {
            if (connection.State == ConnectionState.Closed)
            {
                await connection.OpenAsync();
            }

            string procName = reportType switch
            {
                "Bill_1" => "SKF_BILL1",
                "Bill_2" => "skf_Bill_Attendance",
                "Bill_3" => "SKF_BILL3",
                "Attendance" => "skf_Bill_Attendance",
                "Attendance_AprvStatus" => "SKF_AttendanceAprvStatus",
                _ => throw new ArgumentException("Invalid report type")
            };

            using (SqlCommand cmd = new SqlCommand(procName, (SqlConnection)connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (reportType == "Bill_3")
                {
                    cmd.Parameters.AddWithValue("@Mnth", month);
                }
                else
                {
                    DateTime formattedMonth = DateTime.ParseExact($"{month}-01", "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                    cmd.Parameters.AddWithValue("@ReportType", reportType);
                    cmd.Parameters.AddWithValue("@Mnth", formattedMonth);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }
        }
        finally
        {
            if (connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }

        using (var workbook = new XLWorkbook())
        {
            if (reportType == "Bill_3" && ds.Tables.Count >= 2)
            {
                var wsSummary = workbook.Worksheets.Add(ds.Tables[0], "Final Sheet");
                wsSummary.Columns().AdjustToContents();

                var wsBreakdown = workbook.Worksheets.Add(ds.Tables[1], "Claim Entry Sheet");
                wsBreakdown.Columns().AdjustToContents();
            }
            else
            {
                DataTable dtDefault = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
                var worksheet = workbook.Worksheets.Add(dtDefault, reportType + "_" + month);
                worksheet.Columns().AdjustToContents();
            }

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
    }

    public async Task FreezeReport(string reportType, string month, string freezeStatus, string frozenBy)
    {
        var connection = _context.Database.GetDbConnection();
        try
        {
            if (connection.State == ConnectionState.Closed)
            {
                await connection.OpenAsync();
            }

            string procName = reportType switch
            {
                "Bill_1" => "SKF_BILL1",
                "Bill_2" => "skf_Bill_Attendance",
                "Bill_3" => "SKF_BILL3",
                "Attendance" => "skf_Bill_Attendance",
                "Attendance_AprvStatus" => "SKF_AttendanceAprvStatus",
                _ => throw new ArgumentException("Invalid report type")
            };

            DateTime dtMonth = DateTime.ParseExact($"{month}-01", "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

            using (SqlCommand cmd = new SqlCommand(procName, (SqlConnection)connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();

                // Dynamic explicit bindings matching database patterns perfectly
                cmd.Parameters.AddWithValue("@ReportType", reportType);

                // Mnth parameter strict checking
                if (reportType == "Bill_3")
                {
                    cmd.Parameters.AddWithValue("@Mnth", month);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Mnth", dtMonth.Date);
                }

                cmd.Parameters.AddWithValue("@Freeze", freezeStatus);
                cmd.Parameters.AddWithValue("@FrozenBy", string.IsNullOrEmpty(frozenBy) ? "System" : frozenBy);

                await cmd.ExecuteNonQueryAsync();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message, ex);
        }
        finally
        {
            if (connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task<bool> IsReportFrozen(string reportType, string month)
    {
        var connection = _context.Database.GetDbConnection();
        string tableName = reportType switch
        {
            "Bill_1" => "SKFBILL1Freeze",
            "Bill_2" => "SKFBILL2Freeze",
            "Bill_3" => "SKFBILL3SummFreeze",
            "Attendance" => "SKFAttendanceFreeze",
            "Attendance_AprvStatus" => "SKFAttendanceAprvFreeze",
            _ => ""
        };

        if (string.IsNullOrEmpty(tableName)) return false;
   
        DateTime dtMonth = DateTime.ParseExact($"{month}-01", "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string fullMonthString = $"{month}-01";
        // Multi-layered validation handling for string formats and proper DATE offsets
        string query = $"SELECT COUNT(1) FROM {tableName} WHERE " +
                       $"([Month] = @mnth)";

        try
        {
            if (connection.State == ConnectionState.Closed) await connection.OpenAsync();

            using (SqlCommand cmd = new SqlCommand(query, (SqlConnection)connection))
            {
                cmd.Parameters.Add("@mnth", SqlDbType.Date).Value = fullMonthString;
                int count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                return count > 0;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Verification failed for {tableName}: {ex.Message}", ex);
        }
        finally
        {
            if (connection.State == ConnectionState.Open) await connection.CloseAsync();
        }
    }
}
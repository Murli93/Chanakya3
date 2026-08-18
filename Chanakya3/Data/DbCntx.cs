using Blazorise;
using Chanakya3.ClientModule;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;



namespace Chanakya3.Data
{
    public class DbCntx : DbContext
    {
        public DbCntx(DbContextOptions<DbCntx> options) : base(options) { }

        public DbSet<Emp_SelfEntry> emp_SelfEntry { get; set; }
        public DbSet<Branch> branch { get; set; }
        public DbSet<Design> design { get; set; }
        public DbSet<Process> process { get; set; }
        public DbSet<Client> Client { get; set; }
        public DbSet<ClPrc> clPrc { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<InterViewPattern> interViewPattern { get; set; }
        public DbSet<ShiftEmployee> shiftEmployee { get; set; }
        public DbSet<JobList> jobList { get; set; }
        public DbSet<Manager> managers { get; set; }
        public DbSet<ShiftList> ShiftMM { get; set; }
        public DbSet<EmpFldr> empFldr { get; set; }
        public DbSet<EmpIDCardPrint> empIDCardPrint { get; set; }
        public DbSet<IDCardPdf> idCardPdf { get; set; }
        public DbSet<IcardPdfProgress> icardPdfPrgs { get; set; }
        public async Task<List<ClPrc>> GetClPrc()
        {
            return await clPrc
                .FromSqlRaw("EXEC GetClPrc")
                .ToListAsync();
        }
        public DbSet<CityMast> cityMast { get; set; }
        public DbSet<JobApplication> JobApp { get; set; } // Add this line
        public DbSet<InterViewList> IntrviewList { get; set; } // Add this line
        public DbSet<Proficiency> Proficiency { get; set; }
        public DbSet<Interview> Interview { get; set; }
        public DbSet<Intrvr> intrvr { get; set; }
        public DbSet<securityHeads> SecurityHeads { get; set; }
        public DbSet<securities> Securities { get; set; }
        public DbSet<PincodeSum> Pincode { get; set; }
        public DbSet<EmployeeSalary> EmployeeSal { get; set; }
        public DbSet<URLErr> urlErr { get; set; }
        public DbSet<EmpRequest> empRequest { get; set; }

        public DbSet<VisitorMaster> VisitorMaster { get; set; }
        public DbSet<VisitorEmployeeDto> VisitorEmployees { get; set; }

        public DbSet<EmpNapsDetails> empNapsDetails { get; set; }
        public DbSet<DailyAttendanceDetail> dailyAttendanceDetails { get; set; }

        public DbSet<MonthItem> monthItem { get; set; }
        public DbSet<Roster> roster { get; set; }
        public DbSet<ExceptionRecord> exceptionRecord { get; set; }
        public DbSet<ExceptionAprvTypeItem> exceptionAprvTypeItem { get; set; }
        public DbSet<ExceptionPendingRecord> exceptionPendingRecord { get; set; }
        public DbSet<AttendanceRecord> attendanceRecord { get; set; }
        public DbSet<AttendanceSummary> attendanceSummary { get; set; }
        public DbSet<ExceptionTypeItem> exceptionTypeItem { get; set; }
        public DbSet<LeavePendingRecord> leavePendingRecord { get; set; }
        public DbSet<LeaveSumm> leaveSumm { get; set; }
        public DbSet<LvTypeItem> lvTypeItem { get; set; }
        public DbSet<CoSumm> coSumm { get; set; }
        public DbSet<LeaveRecord> leaveRecord { get; set; }
        public DbSet<GetShift> getShift { get; set; }
        public DbSet<GetWeekOff> getWeekOff { get; set; }
        public DbSet<EmployeeShift> employeeShift { get; set; }
        public DbSet<EmployeeManualAttlist> employeeManualAttlist { get; set; }
        public DbSet<TeamAttendanceRecord> teamAttendanceRecord { get; set; }
        public DbSet<DocImage> DocImages { get; set; }
        public DbSet<ClientLogin> clientLogin { get; set; }
        public DbSet<AttendanceRow> attendanceRow { get; set; }
        public DbSet<AttendanceSummaryRow> attendanceSummaryRow { get; set; }
        public DbSet<SKFAttSumm> skfAttSumm { get; set; }
        public DbSet<SKFAttDate> skfAttDate { get; set; }
        public DbSet<SKFAtt> skfAtt { get; set; }
        public DbSet<SKFTrvMap> skfTrvMap { get; set; }
        public DbSet<GPSLocationDt> gpsLocationDt { get; set; }
        public DbSet<DistKm> distKm { get; set; }
        public DbSet<EmployeeImgQue> employeeImgQue { get; set; }
        public DbSet<EmpDoctype> empDoctype { get; set; }
        public async Task<List<JobApplication>> GetFilteredJobApplicationsAsync(DateTime? dateFrom, DateTime? dateTo, string interviewStatus, int? processId)
        {
            var dateFromParam = new SqlParameter("@DateFrom", dateFrom ?? (object)DBNull.Value);
            var dateToParam = new SqlParameter("@DateTo", dateTo ?? (object)DBNull.Value);
            var interviewStatusParam = new SqlParameter("@InterviewStatus", string.IsNullOrEmpty(interviewStatus) ? (object)DBNull.Value : interviewStatus);
            var processIdParam = new SqlParameter("@ProcessId", processId ?? (object)DBNull.Value);

            return await JobApp
                .FromSqlRaw("EXEC GetFilteredJobApplications @DateFrom, @DateTo, @InterviewStatus, @ProcessId", dateFromParam, dateToParam, interviewStatusParam, processIdParam)
                .ToListAsync();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClPrc>()
               .HasOne(cp => cp.Client)
               .WithMany(c => c.ClPrcs)
               .HasForeignKey(cp => cp.CLID);

            modelBuilder.Entity<ClPrc>()
                .HasOne(cp => cp.Process)
                .WithMany(p => p.ClPrcs)
                .HasForeignKey(cp => cp.PRID);

            modelBuilder.Entity<Emp_SelfEntry>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.emp_SelfEntry)
                .HasForeignKey(e => e.BrId);

            modelBuilder.Entity<Emp_SelfEntry>()
                .HasOne(e => e.Design)
                .WithMany(d => d.emp_SelfEntry)
                .HasForeignKey(e => e.DesignId);

            modelBuilder.Entity<Emp_SelfEntry>()
                .HasOne(e => e.ClPrc)
                .WithMany(d => d.emp_SelfEntry)
                .HasForeignKey(e => e.PrcId);

            modelBuilder.Entity<DDLOption>()
                .HasNoKey();
            modelBuilder.Entity<InterViewList>()
                .HasNoKey();

            modelBuilder.Entity<InterviewAnswer>()
                .HasNoKey();
            modelBuilder.Entity<InterViewPattern>()
                .Property(e => e.Options)
                .HasConversion(
                    v => SerializeDDLOptions(v),
                    v => DeserializeDDLOptions(v)
                );
            modelBuilder.Entity<Interview>()
                .Property(e => e.IntrvDetails)
                .HasConversion(
                    v => SerializeInterviewAnswers(v),
                    v => DeserializeInterviewAnswers(v)
                );

            modelBuilder.Entity<securities>()
                .HasKey(s => new { s.EmpId, s.SecId });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employee"); // Maps to SQL Server table "Employee"
                entity.HasKey(e => e.EmpId);
            });

            modelBuilder.Entity<AttendanceSummaryRow>().HasNoKey();

            modelBuilder.Entity<EmpIDCardPrint>()
                .ToTable(tb => tb.HasTrigger("trg_UpdICardValid"));
            modelBuilder.Entity<ExceptionPendingRecord>().HasNoKey();
            modelBuilder.Entity<ExceptionAprvTypeItem>().HasNoKey();
            modelBuilder.Entity<MonthItem>().HasNoKey();
            modelBuilder.Entity<Roster>().HasNoKey();
            modelBuilder.Entity<AttendanceSummary>().HasNoKey();
            modelBuilder.Entity<AttendanceRecord>().HasNoKey();
            modelBuilder.Entity<ExceptionTypeItem>().HasNoKey();
            modelBuilder.Entity<ExceptionRecord>().HasNoKey();
            modelBuilder.Entity<LvTypeItem>().HasNoKey();
            modelBuilder.Entity<LeaveSumm>().HasNoKey();
            modelBuilder.Entity<CoSumm>().HasNoKey();
            modelBuilder.Entity<LeaveRecord>().HasNoKey();
            modelBuilder.Entity<LeavePendingRecord>().HasNoKey();
            modelBuilder.Entity<GetShift>().HasNoKey();
            modelBuilder.Entity<GetWeekOff>().HasNoKey();
            modelBuilder.Entity<EmployeeShift>().HasNoKey();
            modelBuilder.Entity<EmployeeManualAttlist>().HasNoKey();
            modelBuilder.Entity<TeamAttendanceRecord>().HasNoKey();
            modelBuilder.Entity<DailyAttendanceDetail>().HasNoKey();
            modelBuilder.Entity<VisitorEmployeeDto>().HasNoKey();

            base.OnModelCreating(modelBuilder);
        }

        public async Task<List<EmpNapsDetails>> GetEmpNapsDetailsAsync(DateTime? DateF, DateTime? DateT)
        {
            var dateFromParam = new SqlParameter("@DateF", DateF ?? (object)DBNull.Value);
            var dateToParam = new SqlParameter("@DateT", DateT ?? (object)DBNull.Value);
            var result = await empNapsDetails
                .FromSqlRaw("EXEC EmpNapsDetails @DateF, @DateT", dateFromParam, dateToParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<DailyAttendanceDetail>> GetDailyAttendanceDetailsAsync(string month, string empCode)
        {
            var monthParam = new SqlParameter("@Month", string.IsNullOrEmpty(month) ? (object)DBNull.Value : month);
            var empParam = new SqlParameter("@EmpCode", empCode ?? (object)DBNull.Value);


            var result = await dailyAttendanceDetails
                .FromSqlRaw("EXEC ErpLv_AttCardata @Month, @EmpCode", monthParam, empParam)
                .ToListAsync();

            return result;
        }
        public async Task<List<Roster>> GetRostersAsync(string month, string empCode)
        {
            var monthParam = new SqlParameter("@Month", string.IsNullOrEmpty(month) ? (object)DBNull.Value : month);
            var empParam = new SqlParameter("@EmpCode", empCode ?? (object)DBNull.Value);

            var result = await roster
                .FromSqlRaw("EXEC GetRosters @Month, @EmpCode", monthParam, empParam)
                .ToListAsync();

            return result;
        }

        public async Task<List<ExceptionPendingRecord>> GetPenExceptionsAsync(string empCode)
        {
            var empParam = new SqlParameter("@EmpCode", empCode ?? (object)DBNull.Value);
            var result = await exceptionPendingRecord
                .FromSqlRaw("EXEC ErpEmpAttExcp_Pend @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<ExceptionAprvTypeItem>> GetExceptionAprvTypesAsync()
        {
            var result = await exceptionAprvTypeItem
                .FromSqlRaw("EXEC EMSWeb_GetAttExcpAprv")
                .ToListAsync();
            return result;
        }
        public async Task<List<AttendanceRecord>> GetAttendanceRecordsAsync(string month, string empCode, int ty)
        {
            var empParam = new SqlParameter("@EmpCode", empCode ?? (object)DBNull.Value);
            var monthParam = new SqlParameter("@Month", month ?? (object)DBNull.Value);
            var tyParam = new SqlParameter("@Ty", ty);
            var result = await attendanceRecord
                .FromSqlRaw("EXEC ErpLv_AttCardata @Month,@EmpCode,@Ty", monthParam, empParam, tyParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<AttendanceSummary>> GetAttendanceSummaryAsync(string month, string empCode, int ty)
        {
            var empParam = new SqlParameter("@EmpCode", empCode ?? (object)DBNull.Value);
            var monthParam = new SqlParameter("@Month", month ?? (object)DBNull.Value);
            var tyParam = new SqlParameter("@Ty", ty);
            var result = await attendanceSummary
                .FromSqlRaw("EXEC ErpLv_AttCardSumm @Month,@EmpCode,@Ty", monthParam, empParam, tyParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<MonthItem>> GetMonthItemsAsync()
        {
            var result = await monthItem
                .FromSqlRaw("EXEC ErpLv_GetMnthNew")
                .ToListAsync();
            return result;
        }
        public async Task<List<Roster>> GetRosterAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var result = await roster
                .FromSqlRaw("EXEC GetRoaster @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<ExceptionRecord>> GetExceptionsAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var result = await exceptionRecord
                .FromSqlRaw("EXEC ErpEmpAttExcp_List @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<ExceptionTypeItem>> GetExceptionTypesAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var result = await exceptionTypeItem
                .FromSqlRaw("EXEC EMSWeb_GetAttReqType @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<LeavePendingRecord>> GetPenLeaveAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var result = await leavePendingRecord
                .FromSqlRaw("EXEC ErpLvAprv_Pend @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<LeaveSumm>> GetLeaveSummAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var result = await leaveSumm
                .FromSqlRaw("EXEC ErpLvForAprv_Hist @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<LvTypeItem>> GetLeaveTypeAsync()
        {
            var result = await lvTypeItem
                .FromSqlRaw("EXEC ErpLv_GetLvType")
                .ToListAsync();
            return result;
        }
        public async Task<List<CoSumm>> GetCoSummAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var result = await coSumm
                .FromSqlRaw("EXEC EMsWeb_CoSumm @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<LeaveRecord>> GetAppliedLeaveAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var result = await leaveRecord
                .FromSqlRaw("EXEC EmpLv_FlList @EmpCode", empParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<GetShift>> GetShiftOptionsAsync()
        {
            var result = await getShift
                .FromSqlRaw("EXEC GetShfift")
                .ToListAsync();
            return result;
        }
        public async Task<List<GetWeekOff>> GetWeekOffOptionsAsync()
        {
            var result = await getWeekOff
                .FromSqlRaw("EXEC EMSWeb_GetWeekOff")
                .ToListAsync();
            return result;
        }
        public async Task<List<EmployeeShift>> GetEmployeeShiftsAsync(string EmpCode)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var tyParm = new SqlParameter("@Ty", 2);
            var result = await employeeShift
                .FromSqlRaw("EXEC GetTeamShift @EmpCode,@Ty", empParam, tyParm)
                .ToListAsync();
            return result;
        }
        public async Task UpdateEmployeeShiftsAsync(List<string> empCodes, string rosterType
                , int shiftId, int weekOffId, DateTime effectiveDate, string supervisor)

        {

            if (empCodes == null || !empCodes.Any())
                return;

            // Naive implementation: call stored proc per employee. Replace with TVP/bulk logic if supported.

            foreach (var emp in empCodes)
            {
                var pEmp = new SqlParameter("@Empcodes", emp ?? (object)DBNull.Value);
                var pTy = new SqlParameter("@RosterType", rosterType ?? (object)DBNull.Value);
                var pShift = new SqlParameter("@ShiftId", shiftId);
                var pWk = new SqlParameter("@WeekOff", weekOffId);
                var pSup = new SqlParameter("@User", supervisor ?? (object)DBNull.Value);
                var pEff = new SqlParameter("@ChDt", effectiveDate);
                await Database.ExecuteSqlRawAsync(
                    "EXEC EMSWeb_Shft_ChgWeekOff @RosterType, @EmpCodes,  @ShiftId, @WeekOff, @ChDt, @User",
                    pTy, pEmp, pShift, pWk, pEff, pSup);

            }
        }
        public async Task<List<EmployeeManualAttlist>> GetEmployeeAttAsync(string EmpCode, DateTime Nw)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var nwParam = new SqlParameter("@Nw", Nw);
            var result = await employeeManualAttlist
                .FromSqlRaw("EXEC Att_ManList @EmpCode, @Nw", empParam, nwParam)
                .ToListAsync();
            return result;
        }
        public async Task<List<TeamAttendanceRecord>> GetTeamAttendanceAsync(string EmpCode, string Month)
        {
            var empParam = new SqlParameter("@EmpCode", EmpCode ?? (object)DBNull.Value);
            var monthParam = new SqlParameter("@Month", Month ?? (object)DBNull.Value);
            var result = await teamAttendanceRecord
                .FromSqlRaw("EXEC EMSWeb_TeamAttRecord @EmpCode, @Month,@Ty", empParam, monthParam, 2)
                .ToListAsync();
            return result;
        }
        public async Task<List<TeamAttendanceRecord>> GetTeamAttendanceSummaryAsync(string Month, string ERmpCode, int ty)
        {
            var monthParam = new SqlParameter("@Month", Month ?? (object)DBNull.Value);
            var empParam = new SqlParameter("@EmpCode", ERmpCode ?? (object)DBNull.Value);
            var tyParam = new SqlParameter("@Ty", ty);
            var result = await teamAttendanceRecord
                .FromSqlRaw("EXEC ErpLv_AttCardSumm @Month, @EmpCode,@Ty", monthParam, empParam, tyParam)
                .ToListAsync();
            return result;
        }

        public async Task<List<AttendanceRow>> GetAttendanceRowsAsync(DateTime month, string CLGID)
        {
            var monthParam = new SqlParameter("@Month", month);
            var clgidParam = new SqlParameter("@CLGID", CLGID ?? (object)DBNull.Value);
            var result = await attendanceRow
                .FromSqlRaw("EXEC skf_Attendance @Month, @CLGID", monthParam, clgidParam)
                .ToListAsync();
            return result;

        }
        //public async Task<List<AttendanceSummaryRow>> GetAttendanceSummaryRowsAsync(int clid, int? clgIdFilter = null)
        //{
        //    var sql = @"
        //            select b.Dt
        //                , COUNT(distinct a.EmpId) as EmpOnRole
        //                , SUM(case when b.AttStatus in (1,5) and ISNULL(AttSchTy,1) = 1 then 1 else 0 end) as PresentHq
        //                , SUM(case when b.AttStatus in (1,5) and ISNULL(AttSchTy,1) = 2 then 1 else 0 end) as PresentNonHq
        //                , SUM(case when b.AttStatus in  (2) then 1 else 0 end) as Absent
        //             , SUM(case when b.AttStatus in  (3) and ISNULL(AttSchTy,1) = 1 then 1 else 0 end) as HalfDayHq
        //             , SUM(case when b.AttStatus in  (3) and ISNULL(AttSchTy,1) = 2 then 1 else 0 end) as HalfDayNonHq
        //             , SUM(case when b.AttStatus in  (4) then 1 else 0 end) as Leave
        //             , SUM(case when b.AttStatus in  (8) then 1 else 0 end) as WeekOff
        //             , SUM(case when b.AttStatus in  (11) then 1 else 0 end) as HO
        //             , SUM(case when b.AttStatus in  (14) then 1 else 0 end) as CO
        //            from Employee a
        //                inner join Attendance b on a.EmpId = b.empid and dt >= dbo.GetMnthSt(getdate())
        //             inner join SKFRso r on b.Empcode=r.EmpCode
        //                inner join ClPrc c on a.PrcId = c.PrcId
        //                -- if SKFemps is present in same DB, join it and filter by CLGID
        //                left join SKFemps s on a.EmpCode = s.EmpCode
        //            where c.CLID = @clid and a.LvDt is null 
        //            ";

        //    if (clgIdFilter.HasValue)
        //    {
        //        sql += " and s.ClgId = @clgId ";
        //    }

        //    sql += " group by b.Dt order by dt desc";

        //    var clidParam = new SqlParameter("@clid", clid);

        //    if (clgIdFilter.HasValue)
        //    {
        //        var clgParam = new SqlParameter("@clgId", clgIdFilter.Value);
        //        return await attendanceSummaryRow
        //            .FromSqlRaw(sql, clidParam, clgParam)
        //            .AsNoTracking()
        //            .ToListAsync();
        //    }

        //    return await attendanceSummaryRow
        //        .FromSqlRaw(sql, clidParam)
        //        .AsNoTracking()
        //        .ToListAsync();
        //}
        public async Task<List<AttendanceSummaryRow>> GetAttendanceSummaryRowsAsync(int clid, int? clgIdFilter = null)
        {
            var sql = @"
            	        WITH CombinedAttendance AS (
                -- 1. Employees present in SKFRso table
                SELECT b.Dt, a.EmpId, b.AttStatus, b.AttSchTy, s.ClgId
                FROM Employee a
                    INNER JOIN Attendance b ON a.EmpId = b.empid AND b.dt >= dbo.GetMnthSt(GETDATE())
                    INNER JOIN SKFRso r ON b.Empcode = r.EmpCode
                    INNER JOIN ClPrc c ON a.PrcId = c.PrcId
                    LEFT JOIN SKFemps s ON a.EmpCode = s.EmpCode
                WHERE c.CLID = @clid AND a.LvDt IS NULL

                UNION ALL

                -- 2. Employees NOT present in SKFRso table (Duplicates avoid karne ke liye NOT EXISTS)
                SELECT b.Dt, a.EmpId, b.AttStatus, b.AttSchTy, s.ClgId
                FROM Employee a
                    INNER JOIN Attendance b ON a.EmpId = b.empid AND b.dt >= dbo.GetMnthSt(GETDATE())
                    INNER JOIN ClPrc c ON a.PrcId = c.PrcId
                    LEFT JOIN SKFemps s ON a.EmpCode = s.EmpCode
                WHERE c.CLID = @clid 
                  AND a.LvDt IS NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM SKFRso r2 WHERE r2.EmpCode = b.Empcode
                  )
	            )
	            SELECT Dt
		            , COUNT(DISTINCT EmpId) AS EmpOnRole
		            , SUM(CASE WHEN AttStatus IN (1,5) AND ISNULL(AttSchTy,1) = 1 THEN 1 ELSE 0 END) AS PresentHq
		            , SUM(CASE WHEN AttStatus IN (1,5) AND ISNULL(AttSchTy,1) = 2 THEN 1 ELSE 0 END) AS PresentNonHq
		            , SUM(CASE WHEN AttStatus IN (2) THEN 1 ELSE 0 END) AS Absent
		            , SUM(CASE WHEN AttStatus IN (3) AND ISNULL(AttSchTy,1) = 1 THEN 1 ELSE 0 END) AS HalfDayHq
		            , SUM(CASE WHEN AttStatus IN (3) AND ISNULL(AttSchTy,1) = 2 THEN 1 ELSE 0 END) AS HalfDayNonHq
		            , SUM(CASE WHEN AttStatus IN (4) THEN 1 ELSE 0 END) AS Leave
		            , SUM(CASE WHEN AttStatus IN (8) THEN 1 ELSE 0 END) AS WeekOff
		            , SUM(CASE WHEN AttStatus IN (11) THEN 1 ELSE 0 END) AS HO
		            , SUM(CASE WHEN AttStatus IN (14) THEN 1 ELSE 0 END) AS CO
	            FROM CombinedAttendance
	            -- NULL handling: Agar ClgId null hai tab bhi record skip nahi hoga
	            WHERE ClgId = @clid 
	            ";

            var clidParam = new SqlParameter("@clid", clid);
            //var clgParam = new SqlParameter("@clgId", (object)clgIdFilter ?? DBNull.Value);
            if (clgIdFilter.HasValue)
            {
                sql += " or ClgId = @clgId ";
            }
            sql += " group by Dt order by dt desc";
            if (clgIdFilter.HasValue)
            {
                var clgParam = new SqlParameter("@clgId", clgIdFilter.Value);
                return await attendanceSummaryRow
                    .FromSqlRaw(sql, clidParam, clgParam)
                    .AsNoTracking()
                    .ToListAsync();
            }
            return await attendanceSummaryRow
                .FromSqlRaw(sql, clidParam)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<List<SKFAttSumm>> GetSKFAttSummAsync(DateTime month, int clgid)
        {
            var monthParam = new SqlParameter("@Mnth", month);
            var clgidParam = new SqlParameter("@clgid", clgid);
            var result = await skfAttSumm
                .FromSqlRaw("EXEC SKF_AttDtSumm @Mnth, @CLGID", monthParam, clgidParam)
                .AsNoTracking()
                .ToListAsync();
            return result;
        }
        public async Task<List<SKFAttDate>> GetSKFAttDateAsync(DateTime Dt, int clgid)
        {
            var dtParam = new SqlParameter("@Dt", Dt);
            var clgidParam = new SqlParameter("@clgid", clgid);
            var result = await skfAttDate
                .FromSqlRaw("EXEC SKF_AttDtList @Dt, @CLGID", dtParam, clgidParam)
                .AsNoTracking()
                .ToListAsync();
            return result;
        }
        public async Task<string> RunSKF_AttAprvEmpAsync(int AttId, int CLGID)
        {
            try
            {
                var pAttId = new SqlParameter("@AttId", AttId);
                var pClg = new SqlParameter("@CLGID", CLGID);

                await Database.ExecuteSqlRawAsync("EXEC SKF_AttAprvEmp @AttId, @CLGID", pAttId, pClg);
                return "Ok";
            }
            catch (SqlException sx)
            {
                return sx.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> RunSKF_AttAprvEmpExAsync(int AttId, int CLGID, int AttStatus, string? Remark)
        {
            try
            {
                var pAttId = new SqlParameter("@AttId", AttId);
                var pClg = new SqlParameter("@CLGID", CLGID);
                var pStatus = new SqlParameter("@AttStatus", AttStatus);
                var pRemark = new SqlParameter("@Remark", System.Data.SqlDbType.VarChar, 100)
                {
                    Value = (object?)Remark ?? DBNull.Value
                };

                await Database.ExecuteSqlRawAsync("EXEC SKF_AttAprvEmpEx @AttId, @CLGID, @AttStatus, @Remark", pAttId, pClg, pStatus, pRemark);
                return "Ok";
            }
            catch (SqlException sx)
            {
                return sx.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> RunSKF_AttAprvAllAsync(DateTime Dt, int CLGID)
        {
            try
            {
                var pDt = new SqlParameter("@Dt", System.Data.SqlDbType.Date) { Value = Dt.Date };
                var pClg = new SqlParameter("@CLGID", CLGID);

                await Database.ExecuteSqlRawAsync("EXEC SKF_AttAprvAll @Dt, @CLGID", pDt, pClg);
                return "Ok";
            }
            catch (SqlException sx)
            {
                return sx.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<List<SKFTrvMap>> GetSKFTrvMapAsync(int clgid)
        {
            var clgidParam = new SqlParameter("@clgid", clgid);
            var result = await skfTrvMap
                .FromSqlRaw("EXEC SKF_TrvMap @CLGID", clgidParam)
                .AsNoTracking()
                .ToListAsync();
            return result;
        }

        public async Task<decimal?> GetSKFDistAsync(string empCode, DateTime dt)
        {
            try
            {
                var pEmpCode = new SqlParameter("@EmpCode", empCode ?? (object)DBNull.Value);
                var pDt = new SqlParameter("@Dt", System.Data.SqlDbType.Date) { Value = dt.Date };

                var result = await distKm
                    .FromSqlRaw("EXEC SKF_Dist @EmpCode, @Dt", pEmpCode, pDt)
                    .AsNoTracking()
                    .ToListAsync();
                return result[0].Dist;

            }
            catch (SqlException sx)
            {
                throw new InvalidOperationException($"Error executing SKF_Dist procedure: {sx.Message}", sx);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Unexpected error in GetSKFDistAsync: {ex.Message}", ex);
            }
        }

        public async Task<bool> SaveEmpUpdImgUrlAsync(int EmpId, string PhotoPath, string DocImgs)
        {
            try
            {
                var pEmpId = new SqlParameter("@EmpId", EmpId);
                var pPhotoPath = new SqlParameter("@PhotoPath", PhotoPath);
                var pDocImgs = new SqlParameter("@DocImgs", DocImgs);

                await Database.ExecuteSqlRawAsync("EXEC emp_UpdImgUrl @EmpId, @PhotoPath, @DocImgs"
                        , pEmpId, pPhotoPath, pDocImgs);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Add these static helpers inside the DbCntx class (e.g. above OnModelCreating)

        private static string SerializeDDLOptions(List<DDLOption>? value)
        {
            // ensure a non-null payload for serialization
            return JsonSerializer.Serialize(value ?? new List<DDLOption>());
        }

        private static List<DDLOption> DeserializeDDLOptions(string json)
        {
            return string.IsNullOrEmpty(json)
                ? new List<DDLOption>()
                : JsonSerializer.Deserialize<List<DDLOption>>(json) ?? new List<DDLOption>();
        }

        private static string SerializeInterviewAnswers(List<InterviewAnswer>? value)
        {
            return JsonSerializer.Serialize(value ?? new List<InterviewAnswer>());
        }

        private static List<InterviewAnswer> DeserializeInterviewAnswers(string json)
        {
            return string.IsNullOrEmpty(json)
                ? new List<InterviewAnswer>()
                : JsonSerializer.Deserialize<List<InterviewAnswer>>(json) ?? new List<InterviewAnswer>();
        }
    }
    [Keyless]
    public class DistKm
    {
        public decimal Dist { get; set; }
    }
    [Keyless]
    public class SKFTrvMap
    {
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string? HQLocation { get; set; }
        public string? RBM { get; set; }
        public string? ZSM { get; set; }
        public int? Icon { get; set; }
        public int? TIco { get; set; }

    }
    [Keyless]
    public class GPSLocationDt
    {
        public string EmpCode { get; set; }
        public DateTime Dt { get; set; }
        public int? Punch { get; set; }
        public int? Trvl { get; set; }
        public int? NonHQ { get; set; }

    }
    public class Client
    {
        [Key]
        public int CLID { get; set; } // Primary Key

        public string? ClientName { get; set; }
        public bool? IsNSB { get; set; }

        // Navigation property for related ClPrc records
        public ICollection<ClPrc> ClPrcs { get; set; }
        [NotMapped]
        public bool IsSelected { get; set; }
    }
    public class Process
    {
        [Key]
        public int PRID { get; set; } // Primary Key

        public string process { get; set; } // Correctly named for clarity

        // Navigation property for related ClPrc records
        public ICollection<ClPrc> ClPrcs { get; set; }
    }

    public class ClPrc
    {
        [Key]
        public int PrcId { get; set; } // Primary Key

        // Foreign Key referencing Client
        public int CLID { get; set; }

        [ForeignKey("CLID")]
        public Client Client { get; set; } // Navigation property to Client

        // Foreign Key referencing Process
        public int PRID { get; set; }

        [ForeignKey("PRID")]
        public Process Process { get; set; } // Navigation property to Process

        public string WorkDescription { get; set; }
        public string? PONo { get; set; }
        public int MinCnt { get; set; }
        public int MaxCnt { get; set; }
        public string? UpdBy { get; set; }
        public DateTime? UpdDt { get; set; }
        public string? AppBy { get; set; }
        public DateTime? AppDt { get; set; }
        public bool Disable { get; set; }
        public bool? MoniterPerf { get; set; }
        public ICollection<Emp_SelfEntry> emp_SelfEntry { get; set; }
    }

    public class Branch
    {
        [Key]
        public int BrId { get; set; }
        public string BranchName { get; set; }
        public bool discon { get; set; }
        public ICollection<Emp_SelfEntry> emp_SelfEntry { get; set; }
        public string State { get; set; }
        public string BranchType { get; set; } // e.g., "Head Office", "Branch Office", etc.
        public string? Address { get; set; }
        public string? GSTNo { get; set; }

    }
    public class Design
    {
        [Key]
        public int DesignId { get; set; } // Primary Key

        public string DesignName { get; set; }
        public byte? Lvl { get; set; }
        public bool? Disabled { get; set; }
        public bool Auth { get; set; } = false;
        public int? Role { get; set; }

        // Navigation Property for Related Emp_SelfEntry Records
        public ICollection<Emp_SelfEntry> emp_SelfEntry { get; set; }
    }

    public class Emp_SelfEntry
    {
        [Key]
        public int SEId { get; set; }
        public string Mobileno { get; set; }
        public string? EmpName { get; set; }
        public int BrId { get; set; }
        [ForeignKey("BrId")]
        public Branch? Branch { get; set; }
        public string? PostingCity { get; set; }
        public int? DesignId { get; set; }
        [ForeignKey("DesignId")]
        public Design? Design { get; set; }
        public string? FatherName { get; set; }
        public string? AdharNo { get; set; }
        public string? Address { get; set; }
        public string? Pincode { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? Gender { get; set; }
        public string? MaritalSt { get; set; }
        public string? Bloodgrp { get; set; }
        public DateTime? Dob { get; set; }
        public bool? Auth { get; set; }
        public DateTime? AuthDt { get; set; }
        public string? AuthUser { get; set; }
        public string? RfName { get; set; }
        public string? RfAddr { get; set; }
        public string? RfPh { get; set; }
        public byte? RfRel { get; set; }
        public string? BkName { get; set; }
        public string? BkBranch { get; set; }
        public string? BkAcc { get; set; }
        public string? PoiNo { get; set; }
        public string? PoaNo { get; set; }
        public string? PerAddr { get; set; }
        public string? PerState { get; set; }
        public string? PerCity { get; set; }
        public string? Perpin { get; set; }
        public int? PrcId { get; set; }
        [ForeignKey("PrcId")]
        public ClPrc? ClPrc { get; set; }
        public string? Achedemic { get; set; }
        public string? Family { get; set; }
        public string? Reference { get; set; }
        public string? Experience { get; set; }
        public string? Documents { get; set; }
        public bool valid { get; set; }
    }

    public class CityMast
    {
        [Key]
        public int CityId { get; set; } // Primary Key

        [Required]
        [StringLength(50)]
        public string CityName { get; set; }

        [Required]
        [StringLength(5)]
        public string State { get; set; }

        [Required]
        [StringLength(6)]
        public string Pincode { get; set; }

        [StringLength(20)] // Nullable by default, no additional annotation needed
        public string StateDisp { get; set; }
    }
    public class Achedemic
    {
        public string Exam { get; set; }
        public string SchoolCollage { get; set; }
        public string UniversityBoard { get; set; }
        public int? PassingYear { get; set; }
        public string? Percentage { get; set; }
    }
    public class Family
    {
        public string Name { get; set; }
        public string Relation { get; set; }
        public string? Age { get; set; }
        public string? Occupation { get; set; }
        public string? Income { get; set; }
    }
    public class Reference
    {
        public string Name { get; set; }
        public string Relation { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string Occupation { get; set; }
    }
    public class Experience
    {
        public string Company { get; set; }
        public string Designation { get; set; }
        public DateTime FromDOJ { get; set; }
        public DateTime DOL { get; set; }
        public int Salary { get; set; }
        public string ReasonForLeaving { get; set; }
        public Experience()
        {
            FromDOJ = new DateTime(DateTime.Now.Year - 1, 1, 1); // Start of current year
            DOL = new DateTime(DateTime.Now.Year, 1, 1); // Start of current year
        }
    }
    public class Document
    {
        public string FileType { get; set; }
        public string FilePath { get; set; }
        public bool Audited { get; set; } = false; // Default to false
    }
    public class LoginForm
    {
        public string EmpCode { get; set; } // Employee Code
        public string OtpCode { get; set; } // OTP entered by the user
        public bool RememberMe { get; set; } = false; // Whether to remember login
        public int SelectedPeriod { get; set; } = 1; // Period for login remembrance
    }
    public class JobApplication
    {
        [Key]
        public int JobId { get; set; }



        [Required]
        public string Name { get; set; }

        [Required]
        [Phone]
        public string MobileNo { get; set; }

        [Required]
        [EmailAddress]
        public string EMail { get; set; }

        [Required]
        public string Education { get; set; }
        public List<string> Proficiencies { get; set; }
        public string ProfileDescription { get; set; }

        public string ResumeFilePath { get; set; }
        public DateTime ApplicationDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Fresh";
        public DateTime? StatusDt { get; set; }
        public int? PrcId { get; set; } // Foreign key to ClPrc
        public string? Intrvr { get; set; }
        public DateTime? IntrvDt { get; set; }
        public string? IntrvLocation { get; set; }
        public string? HrRemark { get; set; }
        public string? RefType { get; set; } // Type of reference (e.g., Employee, Website, etc.)
        public string? RefName { get; set; } // Name of the reference person
        public int? DesignId { get; set; }
        public string? CurrentCTC { get; set; }
        public string? ExpectedCTC { get; set; }
        public string? CTC { get; set; }
        public string? Lang { get; set; }
        public int? JPID { get; set; }
        // Add this property
        [NotMapped]
        public bool Selected { get; set; }
        [NotMapped]
        public string DesignName { get; set; }
        [NotMapped]
        public string Process { get; set; }
        [NotMapped]
        public int Intrvscore { get; set; }
        [NotMapped]
        public int Intrvstatus { get; set; }
        [NotMapped]
        public int? InterviewIID { get; set; }
        [NotMapped]
        public DateTime? IntrvActDt { get; set; }
        [NotMapped]
        public string? IntrvNext { get; set; }
        [NotMapped]
        public DateTime? IntrvNextDt { get; set; }
        public string? Experience { get; set; } // For displaying status in the UI
    }
    public class InterViewList
    {

        public int JobId { get; set; }


        public string Name { get; set; }

        public string MobileNo { get; set; }

        public string EMail { get; set; }

        [Required]
        public string Education { get; set; }
        [Required]

        public List<string> Proficiencies { get; set; }
        public string ProfileDescription { get; set; }

        public string ResumeFilePath { get; set; }
        public DateTime ApplicationDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Fresh";
        public DateTime? StatusDt { get; set; }
        public string? Process { get; set; } // Foreign key to ClPrc
        public string? Intrvr { get; set; }
        public DateTime? IntrvDt { get; set; }
        public string? IntrvLocation { get; set; }
        public string? HrRemark { get; set; }
        public string? RefType { get; set; } // Type of reference (e.g., Employee, Website, etc.)
        public string? RefName { get; set; } // Name of the reference person
        public string? DesignName { get; set; }
        public string? CurrentCTC { get; set; }
        public string? ExpectedCTC { get; set; }

    }
    public class CategoryGroup
    {
        public string Category { get; set; }
        public List<InterViewPattern> Labels { get; set; } = new List<InterViewPattern>();
    }
    public class InterViewPattern
    {
        [Key]
        public int IPId { get; set; }
        public string Category { get; set; }
        public string Label { get; set; }
        public int Ty { get; set; } = 1;
        public List<DDLOption>? Options { get; set; } = new List<DDLOption>(); // ✅ Initialize the list
        public int? Maxmark { get; set; }

    }
    public class DDLOption
    {
        /// <summary>
        /// public Guid Id { get; set; } = Guid.NewGuid(); // Added this line
        /// </summary>
        public string Option { get; set; }
        public int Mark { get; set; }
    }
    public class Interview
    {
        [Key]
        public int IID { get; set; }
        [Required]
        public int? PrcId { get; set; }
        [Required]
        public int JobId { get; set; }
        public string? Intrvr { get; set; }
        public DateTime? IntrvDt { get; set; }
        public string? IntrvLocation { get; set; }

        public List<InterviewAnswer>? IntrvDetails { get; set; }
        public int? Intrvscore { get; set; } // Total marks
        public int? Intrvstatus { get; set; } // 0: Pending, 1: Rejected, 2: Shortlist, 3: Next Interview, 4: Appointed
        public DateTime? IntrvActDt { get; set; }
        public string? IntrvNext { get; set; }
        public DateTime? IntrvNextDt { get; set; }
    }
    public class InterviewAnswer
    {
        public string question { get; set; } = "";
        public string Answer { get; set; } = "";
        public int Marks { get; set; } = 0;
    }
    public class Proficiency
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [NotMapped]
        public bool IsSelected { get; set; }
    }
    public class Intrvr
    {
        [Key]
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
    }

    public class securityHeads
    {
        [Key]
        public int SecId { get; set; }
        public string SecName { get; set; } = string.Empty;
        public string SecGrp { get; set; } = string.Empty;
        public bool Ch3 { get; set; } = false;
    }
    public class securities
    {
        [Key]
        public int EmpId { get; set; }
        [Key]
        public int SecId { get; set; }
        public string? Brids { get; set; }
        public string? PrcIds { get; set; }
        public bool Entprise { get; set; } = false;
        public DateTime? UpdDt { get; set; }
        public string? UpdBy { get; set; }
        public string? UpdHist { get; set; }
    }
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        [Required]
        [StringLength(50)]
        public string EmpCode { get; set; }

        [Required]
        [StringLength(100)]
        public string EmpName { get; set; }

        [Required]
        public int Brid { get; set; }

        [Required]
        public int DesignId { get; set; }

        [Required]
        public DateTime Doj { get; set; }

        [StringLength(100)]
        public string? FatherName { get; set; }

        [StringLength(12)]
        public string? AdharNo { get; set; }

        [Required]
        public bool AllowMobAtt { get; set; } = false;

        public bool Auth { get; set; } = false;
        public DateTime? AuthDt { get; set; }
        [StringLength(50)]
        public string? AuthUser { get; set; }

        [StringLength(50)]
        public string? BkAcc { get; set; }
        [StringLength(50)]
        public string? BkBranch { get; set; }
        [StringLength(100)]
        public string? BkName { get; set; }
        [StringLength(10)]
        public string? bloodgrp { get; set; }

        [StringLength(50)]
        public string? City { get; set; }
        [StringLength(10)]
        public string? CrimAct { get; set; }
        [StringLength(200)]
        public string? curraddr { get; set; }
        [StringLength(50)]
        public string? currcity { get; set; }
        [StringLength(20)]
        public string? CurrPin { get; set; }
        [StringLength(50)]
        public string? CurrState { get; set; }

        public DateTime? DateIss { get; set; }
        public DateTime? DateValid { get; set; }

        [StringLength(50)]
        public string? email { get; set; }

        [StringLength(50)]
        public string? EntryBy { get; set; }
        public DateTime? Entrydt { get; set; }
        [StringLength(50)]
        public string? EntryHost { get; set; }
        public string? ACD { get; set; }
        public string? DocImgs { get; set; }
        public string? EXPR { get; set; }
        public string? FAM { get; set; }
        public string? Modhistory { get; set; }
        public string? REFR { get; set; }

        [StringLength(10)]
        public string? gender { get; set; }
        [StringLength(10)]
        public string? maritalSt { get; set; }
        [Required]
        public bool MobApp { get; set; } = false;
        [StringLength(10)]
        public string? mobileno { get; set; }

        public DateTime? Dob { get; set; }
        [StringLength(100)]
        public string? Icby { get; set; }
        public DateTime? Icdt { get; set; }
        [StringLength(50)]
        public string? Login { get; set; }
        public bool LoginEnbled { get; set; } = false;
        public DateTime? LvDt { get; set; }
        [StringLength(50)]
        public string? LvPostBy { get; set; }
        public string? LvReason { get; set; }
        [StringLength(500)]
        public string? LvRmk { get; set; }
        public DateTime? ModDt { get; set; }
        [StringLength(100)]
        public string? ModUser { get; set; }
        [StringLength(500)]
        public string? PerAddr { get; set; }
        [StringLength(50)]
        public string? perCity { get; set; }
        [StringLength(20)]
        public string? Perpin { get; set; }
        [StringLength(50)]
        public string? PerState { get; set; }
        [StringLength(10)]
        public string? Phone1 { get; set; }
        [StringLength(200)]
        public string? PhotoPath { get; set; }
        [StringLength(50)]
        public string? PoaNo { get; set; }
        [StringLength(50)]
        public string? PoiNo { get; set; }
        [StringLength(50)]
        public string? PostingCity { get; set; }
        public int? PrcId { get; set; }
        [StringLength(100)]
        public string? PrEmail { get; set; }
        [StringLength(20)]
        public string? pwd { get; set; }
        [StringLength(10)]
        public string? RelCom { get; set; }
        [StringLength(50)]
        public string? SalaryGroup { get; set; }
        public bool Sqllogin { get; set; } = false;

        [ForeignKey("Brid")]
        public Branch Branch { get; set; }

        [ForeignKey("Designid")]
        public Design Design { get; set; }

        [ForeignKey("PrcId")]
        public ClPrc ClPrc { get; set; }
        public string? AssTys { get; set; }

    }
    public class PincodeSum
    {
        [Key]
        public string Pincode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
    }
    public class EmployeeSalary
    {
        [Key]
        public int EmpId { get; set; }
        public DateTime EffDate { get; set; }
        public decimal Basic { get; set; }
        public decimal HRA { get; set; }
        public int PfIncId { get; set; }
        public int AttAction { get; set; }
        public int PF { get; set; }
        public int ESI { get; set; }
        [StringLength(20)]
        public string? PFNo { get; set; }
        [StringLength(20)]
        public string? ESINo { get; set; }
        public int Bonus { get; set; }
        public int PTax { get; set; }
        public int TDS { get; set; }
        [StringLength(10)]
        public string? CompMobNo { get; set; }
        public int MobileLimit { get; set; }
        public int LeavePlan { get; set; }
        public DateTime? ApproveDt { get; set; }
        public int? ApproveId { get; set; }
        [StringLength(50)]
        public string? SalaryGroup { get; set; }
        [StringLength(80)]
        public string? Bank { get; set; }
        [StringLength(25)]
        public string? BankAcc { get; set; }
        public int MobileAllow { get; set; }
        public int MaxConv { get; set; }
        [StringLength(25)]
        public string? IfscCode { get; set; }
    }

    public class VisitorMaster
    {
        [Key]
        public int VisitorId { get; set; }

        [Required(ErrorMessage = "Visitor Name is required")]
        [StringLength(200)]
        public string VisitorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required")]
        [StringLength(20)]
        public string MobileNo { get; set; } = string.Empty;

        [StringLength(200)]
        public string? CompanyName { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Purpose is required")]
        [StringLength(500)]
        public string Purpose { get; set; } = string.Empty;

        [Required(ErrorMessage = "Employee selection is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select an employee")]
        public int EmployeeId { get; set; }

        public DateTime VisitDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime? ApprovalTime { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        public Guid ApprovalToken { get; set; }

        // Interview Specific Fields
        [StringLength(200)]
        public string? PositionAppliedFor { get; set; }

        [StringLength(200)]
        public string? ReferenceBy { get; set; }

        [StringLength(100)]
        public string? InterviewRound { get; set; }

        // Navigation Property
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee? Employee { get; set; }
    }

    public class VisitorEmployeeDto
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; } = "";
        public string EmpCode { get; set; } = "";
        public string mobileno { get; set; } = "";
    }

    public class ShiftEmployee
    {
        [Key]
        public int MSid { get; set; }
        public int SEid { get; set; } = 1;
        public int Empid { get; set; }
        public DateTime Applydate { get; set; }
        public int? MngId { get; set; }
        public int? JobId { get; set; }
        [StringLength(50)]
        public string? Empcode { get; set; }
        [StringLength(50)]
        public string? MEmpcode { get; set; }
        [StringLength(150)]
        public string? JBNAME { get; set; }
        [StringLength(150)]
        public string? shftBy { get; set; }
        public DateTime? shftDt { get; set; }
        [StringLength(150)]
        public string? ShftHost { get; set; }
        public int? ShiftId { get; set; }
        public int WkOff { get; set; }
        public DateTime? NextShiftDt { get; set; }
        public int? NextShiftId { get; set; }
        public DateTime? NextWkOffDt { get; set; }
        public int? NextWkOf { get; set; }
        public int AttSrc { get; set; }
    }
    public class JobList
    {
        [Key]
        public int JobId { get; set; }

        [StringLength(200)]
        public string JobName { get; set; }

        [StringLength(50)]
        public string State { get; set; }
    }
    public class Manager
    {
        [Key]
        public int EmpId { get; set; }

        [StringLength(50)]
        public string EmpCode { get; set; }

        [StringLength(100)]
        public string EmpName { get; set; }

        public int DesignId { get; set; }

        [StringLength(50)]
        public string DesignName { get; set; }

        public int BrId { get; set; }

        [StringLength(50)]
        public string BranchName { get; set; }

        [StringLength(3)]
        public string State { get; set; }

        public int Role { get; set; }

        public int PrcId { get; set; }
    }
    public class ShiftList
    {
        [Key]
        public int ShiftId { get; set; }

        [StringLength(30)]
        public string ShiftName { get; set; }

        public TimeSpan StartShift { get; set; }

        public TimeSpan EndShift { get; set; }

        public int SinglePunchAction { get; set; }

        public int PrMins { get; set; }

        public int HfMins { get; set; }

        public int LateMarginMin { get; set; }
    }

    public class EmpFldr
    {
        [Key]
        public int EmpId { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string BranchName { get; set; }
        public string State { get; set; }
        public string DesignName { get; set; }
        public DateTime? Doj { get; set; }
        public string? ManagerName { get; set; }
        public DateTime? LvDt { get; set; }
        public string? WorkDescription { get; set; }
        public int BrId { get; set; }
        public int DesignId { get; set; }
        public int? PrcId { get; set; }
    }
    public class EmpIDCardPrint
    {
        [Key]
        public int PID { get; set; }
        public int EmpId { get; set; }
        public DateTime? DateIss { get; set; }
        public DateTime? DateValid { get; set; }
        [Required]
        [StringLength(20)]
        public string Listby { get; set; }
        [Required]
        public DateTime Listdt { get; set; }
        public DateTime? PDFdt { get; set; }
        public DateTime? HandOverDt { get; set; }
        public bool Reprint { get; set; } = false;
    }
    public class IDCardPdf
    {
        [Key]
        public int EmpId { get; set; }
        [Required]
        [StringLength(50)]
        public string EmpCode { get; set; }
        [Required]
        [StringLength(100)]
        public string EmpName { get; set; }
        [StringLength(50)]
        public string BranchName { get; set; }
        [StringLength(50)]
        public string DesignName { get; set; }
        [StringLength(50)]
        public string WorkDescription { get; set; }
        [Column(TypeName = "date")]
        public DateTime? Issdate { get; set; }
        [Column(TypeName = "date")]
        public DateTime? ValidTill { get; set; }
        public byte[]? Photo { get; set; }

        [StringLength(20)]
        public string RqEmpCode { get; set; }
        public bool NoCrop { get; set; }
        public string? PhotoPath { get; set; }
    }
    public class IcardPdfProgress
    {
        [Key]
        public string EmpCode { get; set; }
        public int ToPrint { get; set; }
        public int Printed { get; set; }
    }
    public class URLErr
    {
        [Key]
        public int EID { get; set; }

        public DateTime dt { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string? Srv { get; set; }

        [StringLength(200)]
        public string? Msg { get; set; }

        public string? StkTrc { get; set; }
    }

    public class EmpRequest
    {
        [Key]
        public int RqId { get; set; }

        [Required]
        public int EmpId { get; set; }

        [Required]
        public DateTime Dt { get; set; }

        [Required]
        [StringLength(2)]
        public string RqType { get; set; }

        [StringLength(200)]
        public string? TextChange { get; set; }

        [StringLength(500)]
        public string? UploadPath { get; set; }

        [StringLength(20)]
        public string? ApproveBy { get; set; }

        public DateTime? ApproveDt { get; set; }
        public bool Approve { get; set; } = false;
        public string? ApproveRemark { get; set; }
    }


    public class ExceptionAprvTypeItem
    {
        public int Itemid { get; set; }
        public string ItemText { get; set; }
    }

    public class ExceptionPendingRecord
    {
        public int AeId { get; set; }
        public DateTime? Dt { get; set; }
        public string EmpName { get; set; }
        public string AttType { get; set; }
        public string Remark { get; set; }
    }
    public class AprvExceptionRequest
    {
        public string Empcode { get; set; }
        public int Aeid { get; set; }
        public int approveType { get; set; }
        public string Remark { get; set; }
        public DateTime Date { get; set; }
    }
    public class MonthItem
    {
        public int ID { get; set; }
        public string? Mnth { get; set; }
    }
    public class Roster
    {
        public string? Empcode { get; set; }
        public string? EmpName { get; set; }
        public string? Supervisor { get; set; }
        public string? ShiftName { get; set; }
        public string? WeekOff { get; set; }
        public DateTime? NextShiftDt { get; set; }
        public string? NextShift { get; set; }
        public DateTime? NextwkOffDt { get; set; }
        public string? NextWeekOff { get; set; }
    }
    public class AttendanceSummary
    {
        public int Present { get; set; }
        public int Absent { get; set; }
        public int Leave { get; set; }
        public int WeekOff { get; set; }
        public int Holiday { get; set; }
    }

    public class AttendanceRecord
    {
        public string? Dt { get; set; }
        public string? Intime { get; set; }
        public string? OutTime { get; set; }
        public string? AttHrs { get; set; }
        public string? Status { get; set; }
        public string? AttTy { get; set; }
    }
    public class ExceptionTypeItem
    {
        public int Itemid { get; set; }
        public string ItemText { get; set; }
    }
    public class ExceptionRecord
    {
        public DateTime? Dt { get; set; }
        public string EmpName { get; set; }
        public string AttType { get; set; }
        public string Remark { get; set; }
        public DateTime? InsDt { get; set; }
        public int AeId { get; set; }
        public DateTime? AprvDt { get; set; }
        public string Status { get; set; }
    }
    public class RaiseExceptionRequest
    {
        public string Empcode { get; set; }
        public DateTime Date { get; set; }
        public int? ExceptionType { get; set; }
        public string Remark { get; set; }
    }

    public class LvTypeItem
    {
        public int LID { get; set; }
        public string? LvTy { get; set; }
    }

    public class LeaveSumm
    {
        public int Total { get; set; }
        public int LvUsed { get; set; }
        public int balance { get; set; }
    }

    public class CoSumm
    {
        public int CoEarn { get; set; }
        public int CoGrant { get; set; }
        public int CoBal { get; set; }
    }

    public class LeaveRecord
    {
        public string? Dt { get; set; }
        public string? LeaveType { get; set; }
        public int LeaveDays { get; set; }
        public string? Remark { get; set; }
        public string? DateFrom { get; set; }
        public string? DateTO { get; set; }
        public string? ReportTo { get; set; }
        public string? AprvBy { get; set; }
        public string? AprvDt { get; set; }
        public string? AprvStatus { get; set; }
        public string? ApprvRemark { get; set; }
    }

    public class RaiseLeaveRequest
    {
        public string? Empcode { get; set; }
        public DateOnly DateF { get; set; }
        public DateOnly DateT { get; set; }
        public int? LvType { get; set; }
        public string? Remark { get; set; }
    }
    public class LeavePendingRecord
    {
        public string? Dt { get; set; }
        public int Lvid { get; set; }
        public int Empid { get; set; }
        public string? EmpName { get; set; }
        public string? LvTy { get; set; }
        public int LeaveDays { get; set; }
        public string? Remark { get; set; }
        public string? DateF { get; set; }
        public string? DateT { get; set; }
    }
    public class AprvLeaveRequest
    {
        public string Empcode { get; set; }
        public int Lvid { get; set; }
        public int Empid { get; set; }
        public int approveType { get; set; }
        public string Remark { get; set; }
        public DateTime? Date { get; set; }
    }
    public class GetShift
    {
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
    }

    public class GetWeekOff
    {
        public int ItemId { get; set; }
        public string ItemText { get; set; }
    }

    public class EmployeeShift
    {
        public string? Empcode { get; set; }
        public string? EmpName { get; set; }
        public string? ShiftName { get; set; }
        public string WeekOff { get; set; }
        public DateTime? NextShiftDt { get; set; }
        public string? NextShift { get; set; }
        public string? NextWeekOff { get; set; }

        // UI helper (not persisted)
        [NotMapped]
        public bool IsSelected { get; set; }
    }
    public class EmployeeManualAttlist
    {
        public int Empid { get; set; }
        public string Empcode { get; set; }
        public string EmpName { get; set; }
        public string? YestAtt { get; set; }
        public string? TdyAtt { get; set; }

        // UI helper (not persisted)
        [NotMapped]
        public bool IsSelected { get; set; }
    }
    public class TeamAttendanceRecord
    {
        public string? Empcode { get; set; }
        public string? EmpName { get; set; }
        public string? RBM { get; set; }
        public string? ZSM { get; set; }
        public int? Present { get; set; }
        public int? Absent { get; set; }
        public int? HalfDay { get; set; }
        public int? Leave { get; set; }
        public int? WeekOff { get; set; }
        public int? WrkFrmHm { get; set; }
        public int? HoliDay { get; set; }
        public int? HQPresent { get; set; }
        public int? NoNHQPresent { get; set; }
        public int? HQHalfDay { get; set; }
        public int? NoNHQHalfDay { get; set; }

        public int? CO { get; set; }
        // UI-only fields (Not mapped to DB)
        [NotMapped]
        public bool IsExpanded { get; set; }

        [NotMapped]
        public bool IsLoadingDailyDetails { get; set; }

        [NotMapped]
        public List<DailyAttendanceDetail> DailyDetails { get; set; } = new List<DailyAttendanceDetail>();
    }

    public class DailyAttendanceDetail
    {
        public string? Dt { get; set; }
        public string? Status { get; set; }
        public string? InTime { get; set; }
        public string? OutTime { get; set; }
        public string? AttHrs { get; set; }
        public string? AttTy { get; set; }
        public string? WrkStatus { get; set; }
    }
    // Add this class inside the Chanakya3.Data namespace

    public class DocImage
    {
        [Key]
        public int DocImgId { get; set; }
        public byte Seq { get; set; }
        [Required]
        public byte[] Img { get; set; }
        public byte[]? Thumb { get; set; }
        public DateTime? InsDt { get; set; }
        public byte? Doctype { get; set; }
        public byte? Ext { get; set; }
        public DateTime? Dt { get; set; }
        [StringLength(5)]
        public string? ExeV { get; set; }
        [Required]
        public int LinkType { get; set; }
        [Required]
        public int LinkId { get; set; }
        [StringLength(200)]
        public string? Remarks { get; set; }
        public int? DIID { get; set; }
        [StringLength(50)]
        public string? caption { get; set; }
        public DateTime? DnyDt { get; set; }
        [StringLength(100)]
        public string? DnyBY { get; set; }
    }
    public class ClientLogin
    {
        [Key]
        public int CLGID { get; set; }
        [Required]
        public int CLID { get; set; }

        [Required]
        [StringLength(100)]
        public string ClientName { get; set; }

        [StringLength(50)]
        public string ClientDesign { get; set; }

        [Required]
        [StringLength(20)]
        public string MobileNo { get; set; }

        public DateTime InsDt { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string InsBy { get; set; }

        public bool Enabled { get; set; } = true;

        public long? LastOTP { get; set; }

        public DateTime? LastOtpDt { get; set; }
        public string? DSGDetail { get; set; }
        public string? EmailId { get; set; }
        public bool IsAdmin { get; set; } = false;
    }

    [Keyless]
    public class AttendanceRow
    {
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string HQLocation { get; set; }
        public decimal PresentHQ { get; set; }
        public decimal PresentNonHQ { get; set; }
        public decimal Present { get; set; }
        public int Absent { get; set; }
        public int Leave { get; set; }
        public string? A1 { get; set; }
        public string? T1 { get; set; }
        public string? A2 { get; set; }
        public string? T2 { get; set; }
        public string? A3 { get; set; }
        public string? T3 { get; set; }
        public string? A4 { get; set; }
        public string? T4 { get; set; }
        public string? A5 { get; set; }
        public string? T5 { get; set; }
        public string? A6 { get; set; }
        public string? T6 { get; set; }
        public string? A7 { get; set; }
        public string? T7 { get; set; }
        public string? A8 { get; set; }
        public string? T8 { get; set; }
        public string? A9 { get; set; }
        public string? T9 { get; set; }
        public string? A10 { get; set; }
        public string? T10 { get; set; }
        public string? A11 { get; set; }
        public string? T11 { get; set; }
        public string? A12 { get; set; }
        public string? T12 { get; set; }
        public string? A13 { get; set; }
        public string? T13 { get; set; }
        public string? A14 { get; set; }
        public string? T14 { get; set; }
        public string? A15 { get; set; }
        public string? T15 { get; set; }
        public string? A16 { get; set; }
        public string? T16 { get; set; }
        public string? A17 { get; set; }
        public string? T17 { get; set; }
        public string? A18 { get; set; }
        public string? T18 { get; set; }
        public string? A19 { get; set; }
        public string? T19 { get; set; }
        public string? A20 { get; set; }
        public string? T20 { get; set; }
        public string? A21 { get; set; }
        public string? T21 { get; set; }
        public string? A22 { get; set; }
        public string? T22 { get; set; }
        public string? A23 { get; set; }
        public string? T23 { get; set; }
        public string? A24 { get; set; }
        public string? T24 { get; set; }
        public string? A25 { get; set; }
        public string? T25 { get; set; }
        public string? A26 { get; set; }
        public string? T26 { get; set; }
        public string? A27 { get; set; }
        public string? T27 { get; set; }
        public string? A28 { get; set; }
        public string? T28 { get; set; }
        public string? A29 { get; set; }
        public string? T29 { get; set; }
        public string? A30 { get; set; }
        public string? T30 { get; set; }
        public string? A31 { get; set; }
        public string? T31 { get; set; }
    }
    [Keyless]
    public class AttendanceSummaryRow
    {
        public DateTime Dt { get; set; }
        public int EmpOnRole { get; set; }
        public int PresentHq { get; set; }
        public int PresentNonHq { get; set; }
        public int HalfdayHq { get; set; }
        public int HalfdayNonHq { get; set; }
        public int Absent { get; set; }
        public int Leave { get; set; }
        public int WeekOff { get; set; }
        public int Ho { get; set; }

        public int Co { get; set; }
    }
    public class SKFAttSumm
    {
        [Key]
        public DateTime Dt { get; set; }
        public int? TotalEmps { get; set; }
        public int? PrHQ { get; set; }
        public int? PrNonHQ { get; set; }
        public int? Halfday { get; set; }
        public int? Leave { get; set; }
        public int? Absent { get; set; }
        public int? WkOffHldy { get; set; }
        public int? NSBBPOAprv { get; set; }
        public int? RBMAprv { get; set; }
        public int? ZSMAprv { get; set; }
        public int? ClntAprv { get; set; }
        public int? AprvPending { get; set; }
    }
    [Keyless]
    public class SKFAttDate
    {
        public DateTime Dt { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string? HQLocation { get; set; }
        public string? Zone { get; set; }
        public string? State { get; set; }
        public string? Att { get; set; }
        public string? HqNHq { get; set; }
        public int? AEId { get; set; }
        public int? ExcpAprv { get; set; }
        public int? NSBBPOAprv { get; set; }
        public int? RBMAprv { get; set; }
        public int? ZSMAprv { get; set; }
        public int? ClntAprv { get; set; }
        public int? CanAprv { get; set; }
        public int AttId { get; set; }
    }
    public class SKFAtt
    {
        [Key]
        public int AttId { get; set; }
        // Required per DDL
        public string? NSBBPOby { get; set; }
        public DateTime? NSBBPOdt { get; set; }
        public string? RBMby { get; set; }
        public DateTime? RBMDt { get; set; }
        public string? ZSMby { get; set; }
        public DateTime? ZSMDt { get; set; }
        public string? Clntby { get; set; }
        public DateTime? ClntDt { get; set; }
    }
    [Keyless]
    public class EmployeeImgQue
    {
        [Key]
        public int ID { get; set; }
        public int EmpId { get; set; }
        public string? Remarks { get; set; }
    }
    public class EmpDoctype
    {
        [Key]
        public int Docid { get; set; }
        public string Doctype { get; set; }
    }
    public class EmpNapsDetails
    {
        [Key]
        public string? Empcode { get; set; }
        public string? EmpName { get; set; }
        public string? PrEmail { get; set; }
        public string? Designation { get; set; }

        public string? FatherName { get; set; }
        public DateOnly? DOJ { get; set; }
        public DateOnly? DOB { get; set; }
        public string? Gender { get; set; }
        public string? City { get; set; }
        public string? MobileNo { get; set; }
        public string? Address { get; set; }
        public string? MartialStatus { get; set; }
        public string? AdharNo { get; set; }
        public string? Qualification { get; set; }
        public string? MotherName { get; set; }
        public string? Bank { get; set; }
        public string? BankAcc { get; set; }
        public string? IFSC { get; set; }
        public string? Docimgs { get; set; }
    }

    }
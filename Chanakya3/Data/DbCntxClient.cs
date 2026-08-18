using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chanakya3.Data
{
    public class DBCntxClient : DbContext
    {
        public DBCntxClient(DbContextOptions<DBCntxClient> options) : base(options) { }

        public DbSet<LeaveApp> LeaveApp { get; set; }
        public DbSet<AttendanceExcp> AttendanceExcp { get; set; }
        public DbSet<Reimbursement> Reimbursements { get; set; }

        // Added DbSet for LeaveMast table
        public DbSet<LeaveMast> LeaveMast { get; set; }

        // Add DbSet for AttCode view (optional; Set<AttCode>() also works)
        public DbSet<AttCode>? AttCode { get; set; }

        public DbSet<SKFemps> SKFemps { get; set; }

        public DbSet<SKFRso> SKFRso { get; set; }

        public DbSet<SKFNotification> SKFNotifications { get; set; }

        public DbSet<Fldvisitlog> FldVisitLogs { get; set; }

        // DbSet for Tasks table
        public DbSet<Tasks> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveApp>(eb =>
            {
                eb.ToTable("LeaveApp");
                eb.HasKey(e => e.Lvid);
                eb.Property(e => e.Lvid).ValueGeneratedOnAdd();

                eb.Property(e => e.Dt).HasColumnType("date");
                eb.Property(e => e.DateF).HasColumnType("date");
                eb.Property(e => e.DateT).HasColumnType("date");
                eb.Property(e => e.PostDt).HasColumnType("date");

                eb.Property(e => e.AprvDt).HasColumnType("datetime");
                eb.Property(e => e.HrAprvDt).HasColumnType("datetime");
                eb.Property(e => e.InsDt).HasColumnType("datetime");
                eb.Property(e => e.RejSmsDt).HasColumnType("datetime");

                eb.Property(e => e.InCaseAmt).HasColumnType("float");

                eb.Property(e => e.Remark).HasMaxLength(2000);
                eb.Property(e => e.ApprvRemark).HasMaxLength(2000);
                eb.Property(e => e.HrRemark).HasMaxLength(2000);

                eb.Property(e => e.AprvBy).HasMaxLength(70);
                eb.Property(e => e.InsBy).HasMaxLength(70);
                eb.Property(e => e.HrAprvBy).HasMaxLength(70);
                eb.Property(e => e.ReportTo).HasMaxLength(200);
            });

            modelBuilder.Entity<AttendanceExcp>(eb =>
            {
                eb.ToTable("AttendanceExcp");

                // Database has a composite primary key (Dt, EmpId, AttTy) while AEId is an IDENTITY column.
                eb.HasKey(e => new { e.Dt, e.EmpId, e.AttTy });

                eb.Property(e => e.AEId).ValueGeneratedOnAdd();

                eb.Property(e => e.Dt).HasColumnType("date").IsRequired();
                eb.Property(e => e.DtT).HasColumnType("date");

                eb.Property(e => e.EmpId).IsRequired();
                eb.Property(e => e.Empcode).HasMaxLength(10);
                eb.Property(e => e.AttTy).IsRequired();

                eb.Property(e => e.Remark).HasMaxLength(1000);
                eb.Property(e => e.ReportingTo).HasMaxLength(20);

                eb.Property(e => e.Insby).HasMaxLength(70);
                eb.Property(e => e.InsDt).HasColumnType("datetime");

                eb.Property(e => e.Aprv);
                eb.Property(e => e.AprvDt).HasColumnType("datetime");
                eb.Property(e => e.Aprvby).HasMaxLength(100);
                eb.Property(e => e.AprvRemark).HasMaxLength(2000);
            });

            modelBuilder.Entity<Reimbursement>(eb =>
            {
                eb.ToTable("Reimbursements");
                eb.HasKey(e => e.RID);
                eb.Property(e => e.RID).ValueGeneratedOnAdd();

                eb.Property(e => e.EmpCode).HasMaxLength(20).HasColumnType("varchar(20)");
                eb.Property(e => e.ExpDate).HasColumnType("date");
                eb.Property(e => e.TravelLoc).HasMaxLength(50);
                eb.Property(e => e.Category).HasMaxLength(50);
                eb.Property(e => e.FromLoc).HasMaxLength(50);
                eb.Property(e => e.ToLoc).HasMaxLength(50);
                eb.Property(e => e.TravelMode).HasMaxLength(50);

                eb.Property(e => e.Amount).HasColumnType("decimal(9,2)");

                eb.Property(e => e.BillPath).HasMaxLength(500);
                eb.Property(e => e.Status).HasMaxLength(40);

                eb.Property(e => e.InsDt).HasColumnType("datetime");
                eb.Property(e => e.ApprovedDate).HasColumnType("datetime");
                eb.Property(e => e.RBMApprvDt).HasColumnType("datetime");
                eb.Property(e => e.ZSMapprvDt).HasColumnType("datetime");

                eb.Property(e => e.ApprovedBy).HasMaxLength(200);
                eb.Property(e => e.RBMApprvBy).HasMaxLength(20);
                eb.Property(e => e.ZSMapprvBy).HasMaxLength(20);
            });

            // Mapping for LeaveMast table (new entity)
            modelBuilder.Entity<LeaveMast>(eb =>
            {
                eb.ToTable("LeaveMast");
                eb.HasKey(e => e.LID);
                eb.Property(e => e.LID).ValueGeneratedOnAdd();

                eb.Property(e => e.LvTy).HasMaxLength(50);
                eb.Property(e => e.LvDays).HasDefaultValue(0);
                eb.Property(e => e.InsDt).HasColumnType("datetime").HasDefaultValueSql("getdate()");
                eb.Property(e => e.InsBy).HasMaxLength(70).HasDefaultValueSql("suser_sname()");
            });

            // Explicit mapping for AttCode view (keyless)
            modelBuilder.Entity<AttCode>(eb =>
            {
                eb.HasNoKey();
                // AttCode is a view (or table) — using ToView keeps EF from issuing INSERT/UPDATE.
                eb.ToView("AttCode");
                eb.Property(a => a.AttTy).HasColumnName("AttTy");
                eb.Property(a => a.Descp).HasColumnName("Descp").HasMaxLength(200);
                eb.Property(a => a.AttStatus).HasColumnName("AttStatus").HasMaxLength(50);
            });
          
            modelBuilder.Entity<SKFemps>(se =>
            {
                se.HasNoKey();
            });

            modelBuilder.Entity<SKFRso>(eb =>
            {
                eb.HasNoKey();
            });

            modelBuilder.Entity<Fldvisitlog>(entity =>
            {
                modelBuilder.Entity<Fldvisitlog>()
                    .ToTable("FldVisitLog");

                entity.HasKey(e => e.FVID);

                entity.Property(e => e.FVID)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.EmpCode)
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(e => e.VisitType)
                      .HasMaxLength(25)
                      .IsRequired();

                entity.Property(e => e.Details)
                      .HasMaxLength(200);

                entity.Property(e => e.ImgPath)
                      .HasMaxLength(500);

                entity.Property(e => e.ReviewRemark)
                      .HasMaxLength(200);

                entity.Property(e => e.ReviewBy)
                      .HasMaxLength(50);

                entity.Property(e => e.Dt)
                      .HasDefaultValueSql("(getdate())");
            });

            // Mapping for Tasks table
            modelBuilder.Entity<Tasks>(eb =>
            {
                eb.ToTable("Tasks");
                eb.HasKey(e => e.TID);
                eb.Property(e => e.TID).ValueGeneratedOnAdd();

                eb.Property(e => e.EmpCode).HasMaxLength(20).HasColumnType("varchar(20)");
                eb.Property(e => e.AssignBy).HasMaxLength(50);
                eb.Property(e => e.AssignDt).HasColumnType("datetime");
                eb.Property(e => e.DateFrom).HasColumnType("datetime");
                eb.Property(e => e.DateTo).HasColumnType("datetime");
                eb.Property(e => e.TaskType).HasMaxLength(20);
                eb.Property(e => e.Subject).HasMaxLength(50);
                eb.Property(e => e.Details).HasColumnType("varchar(max)");
                eb.Property(e => e.Status).HasMaxLength(20);
                eb.Property(e => e.StatusDt).HasColumnType("datetime");
                eb.Property(e => e.StatusBy).HasMaxLength(50);
                eb.Property(e => e.Progress).HasColumnType("varchar(max)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }

    [Table("LeaveApp")]
    public class LeaveApp
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Lvid { get; set; }

        [Column(TypeName = "date")]
        public DateTime? Dt { get; set; }

        public int? EmpId { get; set; }

        public int? LvTy { get; set; }

        public int? LeaveDays { get; set; }

        [StringLength(2000)]
        public string? Remark { get; set; }

        [StringLength(200)]
        public string? ReportTo { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateF { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateT { get; set; }

        [StringLength(70)]
        public string? AprvBy { get; set; }

        public DateTime? AprvDt { get; set; }

        public DateTime? InsDt { get; set; }

        [StringLength(70)]
        public string? InsBy { get; set; }

        public int? Aprv { get; set; }

        [StringLength(2000)]
        public string? ApprvRemark { get; set; }

        [Column(TypeName = "date")]
        public DateTime? PostDt { get; set; }

        [StringLength(2000)]
        public string? HrRemark { get; set; }

        public DateTime? HrAprvDt { get; set; }

        [StringLength(70)]
        public string? HrAprvBy { get; set; }

        public double? InCaseAmt { get; set; }

        public DateTime? RejSmsDt { get; set; }

        public int? LID { get; set; }
        public string? EmpCode { get; set; }
    }

    // New entity class matching LeaveMast table
    [Table("LeaveMast")]
    public class LeaveMast
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LID { get; set; }

        [StringLength(50)]
        public string? LvTy { get; set; }

        public int? LvDays { get; set; }

        public DateTime? InsDt { get; set; }

        [StringLength(70)]
        public string? InsBy { get; set; }
    }

    [Table("AttendanceExcp")]
    public class AttendanceExcp
    {
        // Identity column present in DB but the table uses a composite PK of (Dt, EmpId, AttTy).
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AEId { get; set; }

        [Column(TypeName = "date")]
        public DateTime Dt { get; set; }

        public int EmpId { get; set; }

        [StringLength(10)]
        public string? Empcode { get; set; }

        public int AttTy { get; set; }

        [StringLength(1000)]
        public string? Remark { get; set; }

        [StringLength(20)]
        public string? ReportingTo { get; set; }

        [StringLength(70)]
        public string? Insby { get; set; }

        public DateTime? InsDt { get; set; }

        public int? Aprv { get; set; }

        public DateTime? AprvDt { get; set; }

        [StringLength(100)]
        public string? Aprvby { get; set; }

        [StringLength(2000)]
        public string? AprvRemark { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DtT { get; set; }
    }

    [Table("Reimbursements")]
    public class Reimbursement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RID { get; set; }

        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? EmpCode { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ExpDate { get; set; }

        [StringLength(50)]
        public string? TravelLoc { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [StringLength(50)]
        public string? FromLoc { get; set; }

        [StringLength(50)]
        public string? ToLoc { get; set; }

        [StringLength(50)]
        public string? TravelMode { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? Amount { get; set; }

        [StringLength(500)]
        public string? BillPath { get; set; }

        [StringLength(40)]
        public string? Status { get; set; }

        public DateTime? InsDt { get; set; }

        public string? RejectionRemark {  get; set; }

        public string? RejectBY { get; set; }

        public DateTime? RejectDt { get; set; }
        [StringLength(200)]
        public string? ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [StringLength(20)]
        public string? RBMApprvBy { get; set; }

        public DateTime? RBMApprvDt { get; set; }

        [StringLength(20)]
        [Column("ZSMapprvBy")]
        public string? ZSMapprvBy { get; set; }

        public DateTime? ZSMapprvDt { get; set; }
    }

    public class Fldvisitlog
    {
        public int FVID { get; set; }
        public DateTime? Dt { get; set; }
        public string EmpCode { get; set; } = "";
        [NotMapped]
        public string? EmpName { get; set; }
        public string VisitType { get; set; } = "";
        public string? Details { get; set; }
        public double? Lat { get; set; }
        public double? Lng { get; set; }
        public string? ImgPath { get; set; }
        public string? ReviewRemark { get; set; }
        public string? ReviewBy { get; set; }
    }



    // Keyless mapping for AttCode view/table
    [Keyless]
    [Table("AttCode")]
    public sealed class AttCode
    {
        [Column("AttTy")]
        public int AttTy { get; set; }

        [Column("Descp")]
        [StringLength(200)]
        public string? Descp { get; set; }

        [Column("AttStatus")]
        [StringLength(50)]
        public string? AttStatus { get; set; }
    }
    // Keyless mapping for SKFemps view/table
    [Keyless]
    public class SKFemps
    {
        public string? EmpCode { get; set; }
        public int ClgId { get; set; }
    }

    // Keyless mapping for SKFRso view/table
    [Keyless]
    [Table("SKFRso")]
    public sealed class SKFRso
    {
        [Column("EmpCode")]
        [StringLength(20)]
        public string? EmpCode { get; set; }

        [Column("HQLocation")]
        [StringLength(25)]
        public string? HQLocation { get; set; }

        [Column("Zone")]
        [StringLength(25)]
        public string? Zone { get; set; }

        [Column("State")]
        [StringLength(50)]
        public string? State { get; set; }

        [Column("UpdBy")]
        [StringLength(50)]
        public string? UpdBy { get; set; }

        [Column("UpdDt")]
        public DateTime? UpdDt { get; set; }
        [Column("RBMClgId")]
        public int? RBMClgId { get; set; }

        [Column("ZSMClgId")]
        public int? ZSMClgId { get; set; }

        [Column("ClntClgId")]
        public int? ClntClgId { get; set; }

    }

    [Table("SKF_Notifications")]
    public class SKFNotification
    {
        [Key]
        public int NotifId { get; set; }

        public int SenderEmpCode { get; set; }
        public string? SenderRole { get; set; }

        public int ReceiverEmpCode { get; set; }
        public string? ReceiverRole { get; set; }

        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Remark { get; set; }

        public string? RefType { get; set; }
        public int? RefId { get; set; }

        public string? Status { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? NotificationType { get; set; }
    }



    // Entity mapping for Tasks table
    [Table("Tasks")]
    public class Tasks
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TID { get; set; }

        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? EmpCode { get; set; }

        [StringLength(50)]
        public string? AssignBy { get; set; }

        public DateTime? AssignDt { get; set; }

        public DateTime? DateFrom { get; set; }

        public DateTime? DateTo { get; set; }

        [StringLength(20)]
        public string? TaskType { get; set; }

        [StringLength(50)]
        public string? Subject { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string? Details { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }

        public DateTime? StatusDt { get; set; }

        [StringLength(50)]
        public string? StatusBy { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string? Progress { get; set; }
    }
}

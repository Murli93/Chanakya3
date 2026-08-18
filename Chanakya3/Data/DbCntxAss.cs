using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chanakya3.Data
{
    public class DbCntxAss : DbContext
    {
        public DbCntxAss(DbContextOptions<DbCntxAss> options) : base(options) { }

        public DbSet<assCat> AssCat { get; set; }
        public DbSet<assCatVend> AssCatVend { get; set; }
        public DbSet<assHead> AssHead { get; set; }
        public DbSet<assMast> AssMast { get; set; }
        public DbSet<assMove> AssMove { get; set; }
        public DbSet<assPur> AssPur { get; set; }
        public DbSet<assPurHead> AssPurHead { get; set; }
        public DbSet<assRentHead> AssRentHead { get; set; }
        public DbSet<assRent> AssRent { get; set; }
        public DbSet<assVendor> AssVendor { get; set; }

        // Added DbSet entries for PO and shipment models
        public DbSet<AssetPoMaster> AssetPoMaster { get; set; }
        public DbSet<AssetPoItem> AssetPoItem { get; set; }
        public DbSet<ShipmentMast> ShipmentMast { get; set; }
        public DbSet<assPoTerms> AssetPoTerms { get; set; }

        public DbSet<AssPurIdn> AssPurIdn { get; set; }

        // GPSTrack DbSet
        public DbSet<GPSTrack> GPSTrack { get; set; }

        public DbSet<GPSLocationView> GPSLocationViews { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<assCatVend>()
                .HasKey(x => new { x.VID, x.ACID });

            // GPSTrack fluent configuration
            modelBuilder.Entity<GPSTrack>(eb =>
            {
                eb.HasKey(x => x.GID);

                // SQL table has DEFAULT(GETDATE()) on Dt
                eb.Property(x => x.Dt)
                  .HasColumnType("datetime")
                  .HasDefaultValueSql("getdate()");

                eb.Property(x => x.EmpCode)
                  .IsRequired()
                  .HasMaxLength(20)
                  .HasColumnType("varchar(20)");

                eb.Property(x => x.Lat)
                  .HasColumnType("float");

                eb.Property(x => x.Lng)
                  .HasColumnType("float");
            });

            // Add other Fluent API configurations if needed

            // Add the following fluent mapping inside OnModelCreating(...) to map the keyless view
            modelBuilder.Entity<GPSLocationView>(eb =>
            {
                eb.HasNoKey();
                eb.ToView("GPSLocationView");

                eb.Property(e => e.UserId)
                  .HasColumnType("nvarchar(100)")
                  .HasMaxLength(100)
                  .IsRequired();

                eb.Property(e => e.LogDate)
                  .HasColumnType("datetime")
                  .IsRequired();

                eb.Property(e => e.WorkCode)
                  .HasColumnType("nvarchar(510)")
                  .HasMaxLength(510);

                eb.Property(e => e.Longitude)
                  .HasColumnType("float");

                eb.Property(e => e.Latitude)
                  .HasColumnType("float");
            });
        }
    }

    public class assCat
    {
        [Key]
        public int ACID { get; set; }

        [Required, StringLength(6)]
        public string AssTy { get; set; }

        [Required, StringLength(20)]
        public string AssCatName { get; set; }

        public string InsBy { get; set; }
        public DateTime InsDt { get; set; }
        public ICollection<assCatVend> AssCatVends { get; set; }
        public ICollection<assMast> AssMast { get; set; }
    }

    public class assCatVend
    {
        public int VID { get; set; }
        public int ACID { get; set; }

        [ForeignKey(nameof(VID))]
        public assVendor AssVendor { get; set; }
        [ForeignKey(nameof(ACID))]
        public assCat AssCat { get; set; }
    }

    public class assHead
    {
        [Key]
        public int HID { get; set; }
        [Required, StringLength(6)]
        public string AssTy { get; set; }
        public int? VID { get; set; }
        [ForeignKey(nameof(VID))]
        public assVendor AssVendor { get; set; }
        [Required]
        public DateTime Dt { get; set; }
        [Required, StringLength(50)]
        public string InvNo { get; set; }
        [Required]
        public int BrId { get; set; }
        public decimal? InvValue { get; set; }
        public decimal? GST { get; set; }
        [Required, StringLength(50)]
        public string InsBy { get; set; }
        [Required]
        public DateTime InsDt { get; set; }
        public DateTime? PaymentDueDt { get; set; }
        public int? billingDay { get; set; }
        public string? InvImg { get; set; } // Path or URL to invoice image/pdf
        public string? InOut { get; set; }
    }

    public class assMast
    {
        [Key]
        public int AID { get; set; }
        [Required]
        public int ACID { get; set; }
        [ForeignKey(nameof(ACID))]
        public assCat AssCatName { get; set; }
        [Required, StringLength(50)]
        public string AssetName { get; set; } = string.Empty; // Ensure non-null default
        
        // GST stored as integer percent (0,5,18,40) — make non-nullable and default to 0 to match DB constraint
        public int GST { get; set; } = 0;

        [Required, StringLength(50)]
        public string InsBy { get; set; } = string.Empty; // Ensure non-null default
        [Required]
        public DateTime InsDt { get; set; }
    }

    public class assMove
    {
        [Key]
        public int MID { get; set; }

        [Required]
        public int HID { get; set; }

        // Keep ACID for UI/category semantics
        [Required]
        public int ACID { get; set; }

        [ForeignKey(nameof(ACID))]
        public assCat? AssCat { get; set; }

        // Keep AID mapped so EF includes the column expected by the DB.
        // We'll populate this from ACID at save time (auto-create assMast if needed).
        [Required]
        public int AID { get; set; }

        [ForeignKey(nameof(AID))]
        public assMast? AssMast { get; set; }

        [Required]
        public int FBrId { get; set; }

        [Required]
        public int TBrId { get; set; }

        public string? Narration { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string InsBy { get; set; } = string.Empty; // Ensure non-null default

        [Required]
        public DateTime InsDt { get; set; }
        public string AssType { get; set; }
    }

    public class assPurHead
    {
        [Key]
        public int HID { get; set; }

        [Required, StringLength(6)]
        public string AssTy { get; set; } = string.Empty;

        public int? VID { get; set; }
        [ForeignKey(nameof(VID))]
        public assVendor? AssVendor { get; set; }

        [Required]
        public DateTime Dt { get; set; }

        public DateTime? PaymentDueDt { get; set; }

        [Required, StringLength(50)]
        public string InvNo { get; set; } = string.Empty;

        [Required]
        public int BrId { get; set; }

        // GST rate stored as integer percent (0,5,18,40)
        public int? GSTRate { get; set; }

        // Total GST amount for the header
        [Column(TypeName = "decimal(18,2)")]
        public decimal? GSTAmt { get; set; }

        // Totals
        [Column(TypeName = "decimal(18,2)")]
        public decimal? SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? GrandTotal { get; set; }

        [StringLength(2000)]
        public string? InvImg { get; set; }

        [Required, StringLength(50)]
        public string InsBy { get; set; } = string.Empty;

        [Required]
        public DateTime InsDt { get; set; }

        // Navigation: child purchase rows
        public ICollection<assPur>? AssPurs { get; set; } // keep only this
    }

    public class assPur
    {
        [Key]
        public int PID { get; set; }

        [Required]
        public int HID { get; set; }

        [ForeignKey(nameof(HID))]
        public assPurHead AssPurHead { get; set; }  // parent nav

        [Required]
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public assMast AssMast { get; set; }

        [Required, StringLength(100)]
        public string Narration { get; set; } = string.Empty;

        [StringLength(200)]
        public string? IDN { get; set; }

        [StringLength(200)]
        public string? Specification { get; set; } = string.Empty;
        [Required]
        public int Qty { get; set; }

        [Required]
        public decimal Rate { get; set; }

        [StringLength(10)]
        public string? Unit { get; set; }

        public decimal? Amount { get; set; }


        [Required]
        public int BrId { get; set; }
        [Required]
        public int ACID { get; set; }
        [ForeignKey(nameof(ACID))]
        public assCat AssCat { get; set; }
        public List<AssPurIdn> IDNs { get; set; } = new();
    
    }

    public class AssPurIdn
    {
        [Key]
        public int IdnId { get; set; }

        [Required]
        public int PID { get; set; }

        [ForeignKey(nameof(PID))]
        public assPur AssPur { get; set; } = null!;

        [Required, StringLength(200)]
        public string IdnNumber { get; set; } = string.Empty;

        public string? InsBy { get; set; }
        public DateTime? InsDt { get; set; }
    }

    public class assRentHead
    {
        [Key]
        public int RID { get; set; }

        [Required]
        public int VID { get; set; }

        [Required]
        [MaxLength(50)]
        public string TType { get; set; } = string.Empty;

        [Required]
        public int BrId { get; set; }

        [Required]
        public int BillingDay { get; set; }

        /* ----------- Audit Columns (as per DB) ----------- */

        [MaxLength(50)]
        public string? InsertedBY { get; set; }

        public DateTime? InsertedOn { get; set; }

        /* ----------- Navigation Properties ----------- */

        [ForeignKey(nameof(VID))]
        public virtual assVendor? AssVendor { get; set; }
    }

    public class assRent
    {
        [Key]
        public int RRID { get; set; }

        [Required]
        public int RID { get; set; }

        [ForeignKey(nameof(RID))]
        public assHead? AssHead { get; set; }

        [Required]
        public int AID { get; set; }

        [ForeignKey(nameof(AID))]
        public assMast? AssMast { get; set; }

        public int ACID { get; set; }
        [ForeignKey(nameof(ACID))]
        public assCat? AssCat { get; set; }

        [Required]
        public int Qty { get; set; }

        [Required]
        public decimal RecrRate { get; set; }

        [StringLength(50)]
        public string? IDN { get; set; }        // made nullable

        [Required]
        public int BrId { get; set; }
    }


    [Index(nameof(MobileNo), IsUnique = true)]
    [Index(nameof(GSTNo), IsUnique = true)]
    [Index(nameof(MailID),IsUnique = true)]
    public class assVendor : IValidatableObject
    {
        [Key]
        public int VID { get; set; }

        [StringLength(100)]
        public string? VendorName { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [StringLength(10)]
        public string? Pin { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [StringLength(20)]
        public string? MobileNo { get; set; }

        [StringLength(20)]
        public string? Mobile2 { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        // Existing GST No (kept nullable because we allow PAN alternative)
        [StringLength(30)]
        public string GSTNo { get; set; }

        // New fields
        [StringLength(20)]
        public string? PanCardNo { get; set; }

        [Required]
        [StringLength(100)]
        public string? BankName { get; set; }

        [Required]
        [StringLength(50)]
        public string BankAccountNo { get; set; }

        [Required]
        [StringLength(20)]
        public string IFSC { get; set; }

        // Paths to uploaded files (relative web paths)
        [StringLength(500)]
        public string? GstCertPath { get; set; }

        [StringLength(500)]
        public string? ChequePath { get; set; }
        public string AssTys { get; set; }
        public string? Doc1 { get; set; }
        public string? Doc2 { get; set; }

        public string? MailID { get; set; }

        // Conditional validation:
        // - If PanCardNo is empty/null then GSTNo must be numeric and 3..12 digits.
        // - BankName, BankAccountNo and IFSC are required (marked above).
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // If PAN missing then GST must be provided and be 3..12 digits
            if (string.IsNullOrWhiteSpace(PanCardNo))
            {
                if (string.IsNullOrWhiteSpace(GSTNo))
                    yield return new ValidationResult("Either PAN or GST number is required.", new[] { nameof(PanCardNo), nameof(GSTNo) });
                else
                {
                    // GST constraint when PAN missing: numeric only, 3..12 digits
                    var digitsOnly = System.Text.RegularExpressions.Regex.IsMatch(GSTNo, @"^\d{3,12}$");
                    if (!digitsOnly)
                        yield return new ValidationResult("When PAN is not provided, GST number must be numeric and 3 to 12 digits long.", new[] { nameof(GSTNo) });
                }
            }

            // Bank fields are required (also decorated with [Required])
            if (string.IsNullOrWhiteSpace(BankName))
                yield return new ValidationResult("Bank Name is required.", new[] { nameof(BankName) });

            if (string.IsNullOrWhiteSpace(BankAccountNo))
                yield return new ValidationResult("Bank Account No. is required.", new[] { nameof(BankAccountNo) });

            if (string.IsNullOrWhiteSpace(IFSC))
                yield return new ValidationResult("IFSC Code is required.", new[] { nameof(IFSC) });

            // Mobile number validation (redundant if using [RegularExpression], but included for completeness)
            if (string.IsNullOrWhiteSpace(MobileNo))
                yield return new ValidationResult("Mobile No is mandatory.");

            // Mobile number validation (redundant if using [RegularExpression], but included for completeness)
            if (!string.IsNullOrWhiteSpace(MobileNo) && !System.Text.RegularExpressions.Regex.IsMatch(MobileNo, @"^\d{10}$"))
                yield return new ValidationResult("Mobile No must be exactly 10 digits (no spaces or punctuation).", new[] { nameof(MobileNo) });

            if (!string.IsNullOrWhiteSpace(Mobile2) && !System.Text.RegularExpressions.Regex.IsMatch(Mobile2, @"^\d{10}$"))
                yield return new ValidationResult("Mobile No 2 must be exactly 10 digits (no spaces or punctuation).", new[] { nameof(Mobile2) });

            if (!string.IsNullOrWhiteSpace(MailID) && !new EmailAddressAttribute().IsValid(MailID))
                yield return new ValidationResult("Mail ID is not a valid email address.", new[] { nameof(MailID) });

            // Note: file upload presence (GstCertPath/ChequePath) cannot be validated here reliably,
            // because uploads are handled in the Blazor component before saving.
        }

    }

    public class AssetPoMaster
    {
        [Key]
        public int POId { get; set; }

        [Required]
        [StringLength(50)]
        public string PONumber { get; set; }

        [Required]
        public DateTime PODate { get; set; }

        [Required]
        public int VID { get; set; }

        [Required]
        public int ShipmentId { get; set; }
        [Required]
        public int BrId { get; set; }

        [StringLength(20)]
        public string TaxType { get; set; } = "CGST_SGST";
        public DateTime? ApprovedOn { get; set; }

        [StringLength(100)]
        public string? ApprovedBy { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; } = 0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal CGST { get; set; } = 0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SGST { get; set; } = 0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal IGST { get; set; } = 0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; } = 0m;

        [StringLength(50)]
        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? QuotationPdf { get; set; }

        // Navigation properties
        [ForeignKey(nameof(VID))]
        public assVendor? Vendor { get; set; }

        [ForeignKey(nameof(ShipmentId))]
        public ShipmentMast? Shipment { get; set; }

        [ForeignKey(nameof(BrId))]
        public Branch? Branch { get; set; }

        public ICollection<AssetPoItem>? Items { get; set; }
        public string TermsCond { get; set; }
        public string PaymentTerms { get; set; }
    }
    public class assPoTerms
    {
        [Key]
        public int Id { get; set; }
        public string? Ty { get; set; }
        public string? Term { get; set; }
    }

    public class AssetPoItem
    {
        [Key]
        public int POItemId { get; set; }

        [Required]
        public int POId { get; set; }

        [Required, StringLength(500)]
        public string ItemDescription { get; set; } = string.Empty;

        [Required]
        public int Quantity { get; set; }

        [StringLength(20)]
        public string Unit { get; set; } = "Nos";

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public int GST { get; set; } = 0; // 0,5,18,40

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ItemTotal { get; set; }

        // Navigation
        [ForeignKey(nameof(POId))]
        public AssetPoMaster? PO { get; set; }
        public int AID { get; set; }
    }

    [Table("ShipmentMast")]
    public class ShipmentMast
    {
        [Key]
        public int ShipmentId { get; set; }

        [Required, StringLength(200)]
        public string CompanyName { get; set; } = "NSP BPO SOLUTIONS LIMITED";

        [Required, StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required, StringLength(15)]
        public string GSTNo { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }

    public class AssPurIdnConfiguration : IEntityTypeConfiguration<AssPurIdn>
    {
        public void Configure(EntityTypeBuilder<AssPurIdn> builder)
        {
            builder.HasKey(x => x.IdnId);

            builder.HasIndex(x => x.IdnNumber)
                   .IsUnique(); // make unique if required; remove IsUnique() if only per-PID uniqueness needed

            builder.HasOne(x => x.AssPur)
                   .WithMany(p => p.IDNs)
                   .HasForeignKey(x => x.PID)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.IdnNumber).HasMaxLength(200).IsRequired();
        }
    }

    // New: GPSTrack model that maps to the GPSTrack table shown in the DB screenshot
    public class GPSTrack
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GID { get; set; }

        // DB column Dt is nullable and has DEFAULT(GETDATE())
        public DateTime? Dt { get; set; }

        [Required, StringLength(20)]
        public string EmpCode { get; set; } = string.Empty;

        // SQL float -> map to double in .NET
        public double? Lat { get; set; }
        public double? Lng { get; set; }
    }

    // New: Keyless entity type for the GPSLocationView
    public class GPSLocationView
    {
        public string UserId { get; set; } = null!;

        public DateTime LogDate { get; set; }

        public string? WorkCode { get; set; }

        public double? Longitude { get; set; }

        public double? Latitude { get; set; }
        public string Ty { get; set; }
    }

}
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Chanakya3.Data
{
    public class DbCntxB : DbContext
    {
        public DbCntxB(DbContextOptions<DbCntxB> options) : base(options) { }
        public DbSet<JobPosting> jobPosting { get; set; }
    }

    public class JobPosting
    {
        [Key]
        public int JPID { get; set; }
        public string? JobTitle { get; set; }
        public string? JobDescription { get; set; }
        public string? Location { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Vacancies must be atleast 1")]
        public int? Vacancies { get; set; } // Made nullable
        public DateTime? ActiveTill { get; set; } // Made nullable
        public int? Prcld { get; set; }
        public string? RequestedBy { get; set; }
        public string? Salary { get; set; }
    }
}
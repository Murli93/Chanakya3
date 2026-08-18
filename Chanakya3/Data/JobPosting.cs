using System.ComponentModel.DataAnnotations;

public class JobPosting
{
    [Key]
    public int JPID { get; set; }

    [Required(ErrorMessage = "Job Title is required")]
    public string? JobTitle { get; set; }

    [Required(ErrorMessage = "Job Description is required")]
    public string? JobDescription { get; set; }

    [Required(ErrorMessage = "Location is required")]
    public string? Location { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vacancies must be atleast 1")]
    [Required(ErrorMessage = "Vacancies is required")]
    public int? Vacancies { get; set; }

    public DateTime ActiveTill { get; set; }

    [Required(ErrorMessage = "Work Description is required")]
    public int? Prcld { get; set; }

    [Required(ErrorMessage = "Requested By is required")]
    public string? RequestedBy { get; set; }

    public string? Salary { get; set; }
}
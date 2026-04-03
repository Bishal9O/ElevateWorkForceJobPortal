using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForceJobPortal.Models
{
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        public int CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company? Company { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? Location { get; set; }

        public string? SalaryRange { get; set; }

        public string? JobType { get; set; }

        public string? ExperienceRequired { get; set; }

        public string? Requirements { get; set; }

        public string? Benefits { get; set; }

        public DateTime PostedDate { get; set; } = DateTime.Now;

        public DateTime Deadline { get; set; }

        public bool IsActive { get; set; } = true;

        public int ViewsCount { get; set; } = 0;

        public virtual ICollection<Application>? Applications { get; set; }
    }
}
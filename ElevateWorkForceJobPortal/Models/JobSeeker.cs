using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForceJobPortal.Models
{
    public class JobSeeker
    {
        [Key]
        public int SeekerId { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public string? ResumeUrl { get; set; }

        public string? Skills { get; set; }

        public int YearsExperience { get; set; }

        public string? Education { get; set; }

        public string? Location { get; set; }

        public string? CurrentCompany { get; set; }

        public string? CurrentPosition { get; set; }

        public virtual ICollection<Application>? Applications { get; set; }

        public virtual ICollection<SavedJob>? SavedJobs { get; set; }
    }
}
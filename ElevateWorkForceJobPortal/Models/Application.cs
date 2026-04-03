using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForceJobPortal.Models
{
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        public int JobId { get; set; }

        [ForeignKey("JobId")]
        public virtual Job? Job { get; set; }

        public int JobSeekerId { get; set; }

        [ForeignKey("JobSeekerId")]
        public virtual JobSeeker? JobSeeker { get; set; }

        public DateTime AppliedDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending";

        public string? CoverLetter { get; set; }

        public string? AdditionalNotes { get; set; }

        public DateTime? ReviewedDate { get; set; }

        public string? Feedback { get; set; }
    }
}
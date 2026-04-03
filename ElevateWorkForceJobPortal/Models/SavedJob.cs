using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForceJobPortal.Models
{
    public class SavedJob
    {
        [Key]
        public int SavedId { get; set; }

        public int JobSeekerId { get; set; }

        [ForeignKey("JobSeekerId")]
        public virtual JobSeeker? JobSeeker { get; set; }

        public int JobId { get; set; }

        [ForeignKey("JobId")]
        public virtual Job? Job { get; set; }

        public DateTime SavedDate { get; set; } = DateTime.Now;
    }
}
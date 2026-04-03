using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForceJobPortal.Models
{
    public class Company
    {
        [Key]
        public int CompanyId { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [Required]
        public string CompanyName { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Website { get; set; }

        public string? Industry { get; set; }

        public string? CompanySize { get; set; }

        public string? Description { get; set; }

        public string? LogoUrl { get; set; }

        public bool IsVerified { get; set; } = false;

        public virtual ICollection<Job>? Jobs { get; set; }
    }
}
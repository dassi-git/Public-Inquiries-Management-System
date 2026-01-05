using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyCompany.CustomerSupport.Models
{
    [Table("CustomerAppeals", Schema = "dbo")]
    public class CustomerAppeal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; } = null!;

        public string? PhoneNumber { get; set; }

        [Required]
        public string IssueDescription { get; set; } = null!;

        [Required]
        public string Status { get; set; } = "New";

        public DateTime CreatedAt { get; set; }
    }
}
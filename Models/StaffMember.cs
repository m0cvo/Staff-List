using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dBase1.Models
{
    public class StaffMember
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Position { get; set; }
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }

        public StaffMember()
        {
            Id = 0;
            FirstName = string.Empty;
            LastName = string.Empty;
            Position = string.Empty;
            HireDate = DateTime.Now;
            Salary = 0.0M;
        }

    }
}

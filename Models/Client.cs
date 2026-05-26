using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFinancialContol.Models
{
    public class Client
    {
        [Key]
        public Guid Id { get; set; }

        [MaxLength(100, ErrorMessage = "")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Digite Email válido")]
        public string Email { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }
    }
}

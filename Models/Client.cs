using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIFinancialContol.Models
{
    public class Client
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        [StringLength(500, ErrorMessage = "Limite de 500 caractéris")]
        public string Name { get; set; }
        [EmailAddress(ErrorMessage = "Digite Email válido")]
        public string Email { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salari { get; set; }

        public Client()
        {
            Id = Guid.NewGuid();
        }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
    }
}

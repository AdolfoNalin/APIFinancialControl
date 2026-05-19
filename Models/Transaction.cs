using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFinancialContol.Models
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "É necessário a descrição")]
        [MaxLength(100, ErrorMessage = "Maximo de 100 caracteris")]
        public string Description { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [Column(TypeName = "Decimal(18,2)")]
        public decimal Value { get; set; }

        public Transaction()
        {
            Id = Guid.NewGuid();
        }

        [JsonIgnore]
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}
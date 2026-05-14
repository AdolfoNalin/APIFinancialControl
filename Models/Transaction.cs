using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIFinancialContol.Models
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Column(TypeName = "Decimal(18,2)")]
        public decimal Value { get; set; }

        public Transaction()
        {
            Id = Guid.NewGuid();
        }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
    }
}

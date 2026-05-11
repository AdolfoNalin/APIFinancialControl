using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIFinancialContol.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ClientId { get; set; }

        [Required(ErrorMessage = "É necessário o Login")]
        [StringLength(20)]
        public string Login { get; set; }

        [Required(ErrorMessage = "É necessário a senha")]
        [StringLength(8)]
        public string Password { get; set; }

        public User()
        {
            Id = Guid.NewGuid();
        }

        [ForeignKey(nameof(ClientId))]
        public Client Client { get; set; }
    }
}

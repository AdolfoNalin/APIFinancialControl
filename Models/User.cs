using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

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
        [MaxLength(100, ErrorMessage = "Maximo de caracteris")]
        public string Password { get; set; }

        public User()
        {
            Id = Guid.NewGuid();
        }

        [JsonIgnore]
        [ForeignKey(nameof(ClientId))]
        public Client? Client { get; set; }
    }
}

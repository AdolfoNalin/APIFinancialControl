using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using APIFinancialContol.Models;

namespace APIFinancialContol.Controllers
{
    public class Goals
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "É necessário o Titulo")]
        [MaxLength(100, ErrorMessage = "Maximo de 100 caracteris")]
        public string Title { get; set; }

        [Required(ErrorMessage = "É necessário a descrição da meta")]
        [MaxLength(300, ErrorMessage = "Maximo de 300 caracteris")]
        public string Description { get; set; }

        [Required(ErrorMessage = "É necessário a Data")]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Value { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}
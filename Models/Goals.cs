using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIFinancialContol.Controllers
{
    public class Goals
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
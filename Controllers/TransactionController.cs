using APIFinancialContol.Data;
using APIFinancialContol.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFinancialContol.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TransactionController : Controller
    {
        private readonly APIFinancialControlDbContext _context;

        public TransactionController(APIFinancialControlDbContext context)
        {
            _context = context;
        }

        #region GetAll
        /// <summary>
        /// Method responsable for filter the transaction where userid is equails is id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetAll/{userId}")]
        public async Task<IActionResult> GetAll([FromRoute] Guid id)
        {
            try
            {
                if (id != Guid.Empty)
                {

                    List<Transaction> transactions = await _context.Transaction.Where(t => t.UserId == id).OrderBy(t => t.Date).ToListAsync()
                        ?? throw new ArgumentNullException("Nenhuma transação foi encontrada");

                    return Ok(transactions);
                }
                else
                {
                    throw new ArgumentNullException("id está vazio!");
                }
            }
            catch(ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion
    }
}

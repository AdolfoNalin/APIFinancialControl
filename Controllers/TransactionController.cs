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
        /// <param name="id">Id the user, parameter for search transactions</param>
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
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion

        #region Insert
        /// <summary>
        /// Method responsable for insert the transaction in database
        /// </summary>
        /// <param name="transaction"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        [HttpPost("transaction")]
        public  async Task<IActionResult> Insert([FromBody] Transaction transaction)
        {
            try
            {
                if(transaction is null)
                {
                    throw new ArgumentNullException("Transação é vazia");
                }
                else if(await _context.Transaction.AnyAsync(t => t.UserId == transaction.Id))
                {
                    throw new ArgumentException("Transação já existe no banco de dados");
                }
                else
                {
                    await _context.Transaction.AddAsync(transaction);
                    int value = await _context.SaveChangesAsync();

                    if(value == 1)
                    {
                        return Ok("Transação foi cadastrada com sucesso");
                    }
                    else
                    {
                        return BadRequest("Transação não cadastrada");
                    }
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

        #region Upadate
        /// <summary>
        /// Method responsable for update transaction in database Postgree
        /// </summary>
        /// <param name="transaction"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        [HttpPut("Transaction")]
        public async Task<IActionResult> Update([FromBody] Transaction transaction)
        {
            try
            {
                if (transaction is null)
                {
                    throw new ArgumentNullException("Transação é vazia");
                }
                else if (await _context.Transaction.AnyAsync(t => t.UserId == transaction.Id))
                {
                    _context.Transaction.Update(transaction);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok("Transação foi Atulizado com sucesso");
                    }
                    else
                    {
                        return BadRequest("Transação não Atualizada");
                    }
                }
                else
                {
                    throw new ArgumentException("Transação não existe no banco de dados");
                }
            }
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion

        #region Delete
        /// <summary>
        /// Method responsable for Delete transaction in database
        /// </summary>
        /// <param name="transaction"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        [HttpDelete("Transaction")]
        public async Task<IActionResult> Delete(Transaction transaction)
        {
            try
            {
                if (transaction is null)
                {
                    throw new ArgumentNullException("Transação é vazia");
                }
                else if (await _context.Transaction.AnyAsync(t => t.UserId == transaction.Id))
                { 
                    _context.Transaction.Remove(transaction);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok("Transação foi excluida com sucesso");
                    }
                    else
                    {
                        return BadRequest("Transação não excluida");
                    }
                }
                else
                {
                   
                    throw new ArgumentException("Transação não existe no banco de dados");
                }
            }
            catch (ArgumentNullException ane)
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

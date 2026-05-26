using APIFinancialContol.Data;
using APIFinancialContol.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFinancialContol.Controllers
{
    [ApiController]
    [Route("/api/[Controller]")]
    public class ClientController : Controller
    {
        private readonly APIFinancialControlDbContext _context;

        public ClientController(APIFinancialControlDbContext context)
        {
            _context = context;
        }

        #region GetAll
        /// <summary>
        /// Method get all client inster in database
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAll")]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                List<Client> clients = await _context.Client.OrderBy(c => c.Name).ToListAsync()
                    ?? throw new ArgumentNullException("Nenhum Cliente encontrado");

                return Ok(clients);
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
        /// Method responsable for insert the Client in database
        /// </summary>
        /// <param name="client"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        [HttpPost("Insert")]
        public async Task<IActionResult> Insert([FromBody] Client client)
        {
            try
            {
                if (client is null)
                {
                    throw new ArgumentNullException("Cliente não pode ser nulo");
                }
                else if (await _context.Client.AnyAsync(c => c.Email.Equals(client.Email)))
                {
                    throw new ArgumentException("Email já cadastado");
                }
                else
                {
                    await _context.Client.AddAsync(client);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok(true);
                    }
                    else
                    {
                        return BadRequest(false);
                    }
                }
            }
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch (ArgumentException ae)
            {
                return NotFound(ae.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion

        #region Put
        /// <summary>
        /// Method responsable for Update the client in database
        /// </summary>
        /// <param name="client"></param>
        /// <returns></returns>
        [HttpPut("Put")]
        [Authorize]
        public async Task<ActionResult> PutAsync([FromBody] Client client)
        {
            try
            {
                if (client is null)
                {
                    throw new ArgumentNullException("Cliente não pode ser nulo");
                }
                else if (!await _context.Client.AnyAsync(c => c.Id == client.Id))
                {
                    throw new ArgumentException("Cliente não cadastrado");
                }
                else
                {
                    _context.Client.Update(client);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok(true);
                    }
                    else
                    {
                        return BadRequest(false);
                    }
                }
            }
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch (ArgumentException ae)
            {
                return NotFound(ae.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion

        #region Delete
        /// <summary>
        /// Method responsable for delete client in database
        /// </summary>
        /// <param name="client"></param>
        /// <returns></returns>
        [HttpDelete("Delete/{clientId}")]
        [Authorize]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid clientId)
        {
            try
            {
                if (Guid.Empty == clientId || String.IsNullOrEmpty(clientId.ToString()))
                {
                    throw new ArgumentNullException("Cliente não pode ser nulo");
                }
                else if (await _context.Client.AnyAsync(c => c.Id == clientId))
                {
                    Client client = await _context.Client.Where(c => c.Id == clientId).FirstOrDefaultAsync();
                    _context.Client.Remove(client);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok(true);
                    }
                    else
                    {
                        return BadRequest(false);
                    }
                }
                else
                {
                    throw new ArgumentException("Cliente não existe");
                }
            }
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch (ArgumentException ae)
            {
                return NotFound(ae.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion
    }
}

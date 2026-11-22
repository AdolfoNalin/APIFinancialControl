using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIFinancialContol.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace APIFinancialContol.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    [Authorize]
    public class GoalsController : Controller
    {
        private readonly APIFinancialControlDbContext _context;

        public GoalsController(APIFinancialControlDbContext context)
        {
            _context = context;
        }

        #region GetUserId
        [HttpGet("GetId/{userId}")]
        public async Task<IActionResult> GetAll([FromRoute] Guid userId)
        {
            try
            {
                if (userId == Guid.Empty)
                    throw new ArgumentNullException("Usuário incorreto");

                List<Goals> goals = await _context.Goals.OrderBy(g => g.Date).ToListAsync() ??
                throw new NullReferenceException("Nenhum Meta foi localizada");

                return Ok(goals);
            }
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.ParamName);
            }
            catch (NullReferenceException nre)
            {
                return NotFound(nre.Message);
            }
            catch (System.Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.InnerException}");
            }
        }
        #endregion

        #region Post
        [HttpPost("Post")]
        public async Task<IActionResult> Post([FromBody] Goals goals)
        {
            try
            {
                if (goals is null)
                {
                    throw new ArgumentNullException("Meta está nula");
                }
                else if (await _context.Goals.AnyAsync(g => g.Id == goals.Id ||
                g.Description.ToUpper().Contains(goals.Description.ToUpper())))
                {
                    throw new ArgumentException("Meta já cadastrada");
                }
                else
                {
                    await _context.Goals.AddAsync(goals);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok(true);
                    }
                    else
                    {
                        return BadRequest("Algo deu errado ao salvar");
                    }
                }
            }
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.ParamName);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.InnerException.Message);
            }
        }
        #endregion

        #region Put
        [HttpPut("Update")]
        public async Task<IActionResult> Put([FromBody] Goals goals)
        {
            try
            {
                if (goals is null)
                {
                    throw new ArgumentNullException("Meta está nula");
                }
                else if (await _context.Goals.AnyAsync(g => g.Id == goals.Id ||
                g.Description.ToUpper().Contains(goals.Description.ToUpper())))
                {
                    _context.Goals.Update(goals);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok(true);
                    }
                    else
                    {
                        return BadRequest("Algo deu errado ao salvar");
                    }
                }
                else
                {
                    throw new ArgumentException("Meta não existe no banco de dados");
                }
            }
            catch (ArgumentNullException ane)
            {
                return NotFound(ane.ParamName);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.InnerException.Message);
            }
        }
        #endregion

        #region Delete
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            try
            {
                if (Guid.Empty == id)
                {
                    throw new ArgumentNullException("Id inválido");
                }
                else if (!await _context.Goals.AnyAsync(g => g.Id == id))
                {
                    throw new NullReferenceException("Meta não existe ou já foi deletada do banco de dados");
                }
                else
                {
                    Goals goals = await _context.Goals.Where(g => g.Id == id).FirstAsync();
                    _context.Goals.Remove(goals);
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
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion
    }
}
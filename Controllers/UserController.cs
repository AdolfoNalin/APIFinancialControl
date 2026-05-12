

using APIFinancialContol.Data;
using APIFinancialContol.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIFinancialContol.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {
        private readonly APIFinancialControlDbContext _context;
        public UserController(APIFinancialControlDbContext context)
        {
            _context = context;
        }

        #region Login
        /// <summary>
        /// Method responsble for login the user in System
        /// </summary>
        /// <param name="loginRequest"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                User user = _context.User.Where<User>(u => u.Login.ToUpper().Contains(loginRequest.Login.ToUpper())).FirstOrDefault()
                    ?? throw new ArgumentNullException("Login incorreto", "Tente novamente");

                if (user.Password.Equals(loginRequest.Password))
                {
                    return Ok(user);
                }
                else
                {
                    throw new ArgumentException("Senha incorreta", "Tente novamente");
                }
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

        #region Insert
        /// <summary>
        /// Method responsable for inset the user in database
        /// </summary>
        /// <param name="client"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        [HttpPost("Inset")]
        public async Task<IActionResult> Inset([FromBody] Client client, string Password)
        {
            try
            {
                if (client != null && String.IsNullOrEmpty(Password))
                {
                    User user = new User()
                    {
                        ClientId = client.Id,
                        Login = client.Login,
                        Password = Password
                    };

                    await _context.User.AddAsync(user);
                    int value = await _context.SaveChangesAsync();

                    if (value == 1)
                    {
                        return Ok(user);
                    }
                    else
                    {
                        return BadRequest("Infelizmente não foi possivel salvar o usuário");
                    }
                }
                else
                {
                    throw new ArgumentException("Cliente ou a senha estão vazio, Verifique!");
                }
            }
            catch(ArgumentException ae)
            {
                return NotFound(ae.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion

        #region Update
        /// <summary>
        /// Method responsable for update the user in database
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPut("Update")]
        [Authorize]
        public async Task<IActionResult> Update([FromBody] User user)
        {
            try
            {
                if(user is null)
                {
                    throw new ArgumentNullException("Usuário está vazio");
                }
                else
                {
                    if(_context.User.Any(u => u.Id == user.Id))
                    {
                        _context.User.Update(user);
                        int value = await _context.SaveChangesAsync();

                        return Ok("Usuário foi ataulizado com sucesso");
                    }
                    else
                    {
                        throw new ArgumentException("Usuário não existe no banco de dados");
                    }
                }
            }
            catch(ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch(ArgumentException ae)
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
        /// Method responsable for delete the user in database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("Delete")]
        [Authorize]
        public async Task<ActionResult> Delete([FromRoute] Guid id)
        {
            try
            {
                if(_context.User.Any(_u => _u.Id == id))
                {
                    User user = _context.User.Where(u => u.Id == id).FirstOrDefault()
                        ?? throw new ArgumentNullException("Usuário não encontrado");

                    _context.Remove(user);
                    int value = await _context.SaveChangesAsync();

                    if(value == 1)
                    {
                        return Ok($"Usuário: {user.Login} foi deletado com sucesso!");
                    }
                    else
                    {
                        return BadRequest("Houve um erro no banco de dados, infelizmente não foi possivel deletar");
                    }
                }
                else
                {
                    throw new ArgumentException("Usuário não existe no banco de dados");
                }
            }
            catch(ArgumentNullException ane)
            {
                return NotFound(ane.Message);
            }
            catch(ArgumentException ae)
            {
                return NotFound(ae.Message);
            }
            catch(Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}");
            }
        }
        #endregion
    }
}

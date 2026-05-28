

using APIFinancialContol.Data;
using APIFinancialContol.Helpers;
using APIFinancialContol.Models;
using APIFinancialContol.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIFinancialContol.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly APIFinancialControlDbContext _context;
        private readonly TokenService _tokenService;
        public UserController(APIFinancialControlDbContext context, TokenService token)
        {
            _context = context;
            _tokenService = token;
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
                if(loginRequest != null)
                {
                    User user = _context.User.Where<User>(u => u.Login.ToUpper().Contains(loginRequest.Login.ToUpper())).FirstOrDefault()
                        ?? throw new NullReferenceException("Login incorreto");
        
                    loginRequest.Password = GenerationHash.GeneratePassword(loginRequest.Password);

                    string token = _tokenService.GenerateToken(user);

                    if (user.Password.Equals(loginRequest.Password))
                    {
                        UserRequest request = new UserRequest()
                        {
                            Id = user.Id,
                            ClientId = user.ClientId,
                            Login = loginRequest.Login,
                            Token = token
                        };

                        return Ok(request);
                    }
                    else
                    {
                        throw new ArgumentException("Senha incorreta", "Tente novamente");
                    }
                }
                else
                {
                    throw new ArgumentNullException("Preencha todos os campos");
                }
            }
            catch(NullReferenceException nre)
            {
                return NotFound(nre.Message);
            }
            catch (ArgumentException ae)
            {
                return BadRequest(ae.Message);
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
        [HttpPost("Insert")]
        [AllowAnonymous]
        public async Task<IActionResult> Insert([FromBody] User user)
        {
            try
            {
                if (user != null)
                {
                    user.Password = GenerationHash.GeneratePassword(user.Password);

                    await _context.User.AddAsync(user);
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
                    throw new ArgumentException("Cliente ou a senha estão vazio, Verifique!");
                }
            }
            catch(ArgumentException ae)
            {
                return NotFound(ae.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, {ex.StackTrace}, {ex.HelpLink}, {ex.InnerException}");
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
                return BadRequest(ae.Message);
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
        [HttpDelete("Delete/{id}")]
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

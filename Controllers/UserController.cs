

using APIFinancialContol.Data;
using APIFinancialContol.Models;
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
    }
}

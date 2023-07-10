using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using RestaurantProj.Models;
namespace RestaurantProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AuthController(
            UserManager<IdentityUser> userManager
        )
        {
            _userManager = userManager;
        }

        // GET: api/Users/username
        [HttpGet("{username}")]
        public async Task<ActionResult<Auth>> GetUser(string username)
        {
            IdentityUser user = await _userManager.FindByNameAsync(username);

            if (user == null)
            {
                return NotFound();
            }

            return new Auth
            {
                UserName = user.UserName,
                Email = user.Email
            };
        }
        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<Auth>> Login(Auth user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userManager.CreateAsync(
                new IdentityUser() { UserName = user.UserName, Email = user.Email },
                user.Password
            );

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            user.Password = "";
            return CreatedAtAction("GetUser", new { username = user.UserName }, user);
        }
    }
  
}
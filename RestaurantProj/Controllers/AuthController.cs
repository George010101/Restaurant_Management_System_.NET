using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using RestaurantProj.Models;
using System.ComponentModel.DataAnnotations;

namespace RestaurantProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AuthController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: api/Auth/username
        [HttpGet("{username}")]
        public async Task<ActionResult<UserRegisterDto>> GetUser(string username)
        {
            IdentityUser user = await _userManager.FindByNameAsync(username);

            if (user == null)
            {
                return NotFound();
            }

            return new UserRegisterDto
            {
                UserName = user.UserName,
                Email = user.Email
            };
        }

        // POST: api/Auth/Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserRegisterDto>> Register(UserRegisterDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = new IdentityUser
            {
                UserName = userDto.UserName,
                Email = userDto.Email
            };

            var result = await _userManager.CreateAsync(user, userDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            userDto.Password = "";
            return CreatedAtAction("GetUser", new { username = user.UserName }, userDto);
        }

        // POST: api/Auth/Login
        [HttpPost("Login")]
        public async Task<ActionResult<string>> Login(UserLoginDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                return BadRequest("Invalid username or password");
            }

            var result = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!result)
            {
                return BadRequest("Invalid username or password");
            }

            // Generate and return an authentication token (e.g., JWT)
            var token = GenerateToken(user.UserName);
            return Ok(token);
        }

        private string GenerateToken(string userName)
        {
            // Generate and return an authentication token (e.g., JWT)
            // Implement your own token generation logic here
            // This is just a placeholder example
            var token = "Your generated token for user: " + userName;
            return token;
        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using RestaurantProj.Models;
using NuGet.Protocol.Plugins;
//using Auth0.ManagementApi.Models.Rules; //adds LoginRequest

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
        public async Task<ActionResult<Auth>> Registeration(Auth user)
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
        // POST: api/Users/Login
        [HttpPost("Login")]
        public async Task<ActionResult<string>> Login(Auth model)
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

            var result = await _userManager.AddPasswordAsync(user, model.Password);
            if (!result.Succeeded)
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
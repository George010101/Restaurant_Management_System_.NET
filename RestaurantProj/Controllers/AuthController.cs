using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using RestaurantProj.Models;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;


namespace RestaurantProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;


        public AuthController(UserManager<User> userManager)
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

        public async Task<ActionResult<User>> Register(UserRegisterDto userDto)
           {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            var user = new User
            {
                UserName = userDto.UserName,
                Email = userDto.Email,
                Role = UserRole.Admin

            };

            var result = await _userManager.CreateAsync(user, userDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            userDto.Password = "";

            return CreatedAtAction("GetUser", new { username = user.UserName }, user);

            

        }
        private string GenerateToken(string userName)
        {
            var secretKey = new byte[16]; // 128 bits
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(secretKey);
            }

            var base64SecretKey = Convert.ToBase64String(secretKey);

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(base64SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            
            var tokenOptions = new JwtSecurityToken(
                issuer: "Admin", // Replace with your issuer
                audience: "Staff", // Replace with your audience
                claims: new[] { new Claim(ClaimTypes.Name, userName) },
                expires: DateTime.UtcNow.AddDays(7), // Token expiration time
                signingCredentials: credentials
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            return token;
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

            // Generate the authentication token (e.g., JWT)
            var token = GenerateToken(user.UserName);

            // Return the token as part of the response
            return Ok(new { Token = token });
        }




    }
}

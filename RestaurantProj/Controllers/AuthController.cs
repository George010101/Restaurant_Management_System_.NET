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
        [Authorize]

        public async Task<ActionResult<UserRegisterDto>> GetUser(string username)
        {
            User user = await _userManager.FindByNameAsync(username);

            if (user == null)
            {
                return NotFound();
            }

            var userDto = new UserRegisterDto
            {
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role
            };

            return userDto;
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
                Role = userDto.Role
            };

            var result = await _userManager.CreateAsync(user, userDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            userDto.Password = "";

            return CreatedAtAction("GetUser", new { username = user.UserName }, user);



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

        private string GenerateToken(string userName)
        {
            //SecretKey
            var secretKey = Encoding.ASCII.GetBytes("exampleKeylsjdlkasjdlajdakldsjaslkdjalksdja"); // 128 bits


            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("username", userName)
                }),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha512Signature),
                Expires = DateTime.Now.AddDays(1)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(descriptor);

            return tokenHandler.WriteToken(token);
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using DBFirst.DTOs;
using DBFirst.Models;
using DBFirst.Repositories;
using DBFirst.Services;

namespace DBFirst.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly TokenService _tokenService;

        public AuthController(
            IUserRepository repository,
            TokenService tokenService)
        {
            _repository = repository;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            try
            {
                var existingUser =
                    _repository.GetByEmail(dto.Email);

                if (existingUser != null)
                {
                    return BadRequest(new
                    {
                        message = "Email already registered"
                    });
                }

                var user = new User
                {
                    Name = dto.Name,
                    DateOfBirth = dto.DateOfBirth!.Value,
                    Designation = dto.Designation,
                    Email = dto.Email,
                    PasswordHash =
                        BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    CreatedAt = DateTime.Now
                };

                bool result = _repository.Register(user);

                if (!result)
                {
                    return BadRequest(new
                    {
                        message = "Registration failed"
                    });
                }

                return Ok(new
                {
                    message = "Registration successful"
                });
            }
            catch (DbUpdateException)
            {
                return BadRequest(new
                {
                    message = "Unable to register user"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An internal server error occurred"
                });
            }
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            try
            {
                var user = _repository.GetByEmail(dto.Email);

                if (user == null ||
                    !BCrypt.Net.BCrypt.Verify(
                        dto.Password,
                        user.PasswordHash))
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password"
                    });
                }

                string token =
                    _tokenService.GenerateToken(user);

                return Ok(new
                {
                    message = "Login successful",
                    token = token,
                    userId = user.UserId,
                    name = user.Name,
                    email = user.Email,
                    role = user.Designation
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An internal server error occurred"
                });
            }
        }
    }
}
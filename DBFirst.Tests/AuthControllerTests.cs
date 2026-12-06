using DBFirst.Controllers;
using DBFirst.DTOs;
using DBFirst.Models;
using DBFirst.Repositories;
using DBFirst.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace DBFirst.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<IUserRepository> _repository;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _repository = new Mock<IUserRepository>();

            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Key"] =
                    "ThisIsATestSecretKeyForJWTAuthentication123456",
                ["Jwt:Issuer"] = "DBFirstAPI",
                ["Jwt:Audience"] = "DBFirstClient",
                ["Jwt:ExpiryInMinutes"] = "60"
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            var tokenService = new TokenService(configuration);

            _controller = new AuthController(
                _repository.Object,
                tokenService
            );
        }

        [Fact]
        public void Register_ValidUser_ReturnsOk()
        {
            var dto = new RegisterDto
            {
                Name = "Test Teacher",
                DateOfBirth = new DateOnly(2000, 1, 1),
                Designation = "Teacher",
                Email = "teacher@test.com",
                Password = "Password123"
            };

            User? savedUser = null;

            _repository.Setup(r => r.Register(It.IsAny<User>()))
                .Callback<User>(u => savedUser = u)
                .Returns(true);

            var result = _controller.Register(dto);

            Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(savedUser);

            Assert.True(
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    savedUser!.PasswordHash
                )
            );
        }

        [Fact]
        public void Register_DuplicateEmail_ReturnsBadRequest()
        {
            var dto = new RegisterDto
            {
                Email = "existing@test.com"
            };

            _repository.Setup(r => r.GetByEmail(dto.Email))
                .Returns(new User());

            var result = _controller.Register(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void Login_ValidCredentials_ReturnsOk()
        {
            var user = new User
            {
                UserId = 1,
                Name = "Test Teacher",
                Email = "teacher@test.com",
                Designation = "Teacher",
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword("Password123")
            };

            _repository.Setup(r => r.GetByEmail(user.Email))
                .Returns(user);

            var dto = new LoginDto
            {
                Email = user.Email,
                Password = "Password123"
            };

            var result = _controller.Login(dto);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void Login_InvalidCredentials_ReturnsUnauthorized()
        {
            var dto = new LoginDto
            {
                Email = "invalid@test.com",
                Password = "WrongPassword"
            };

            _repository.Setup(r => r.GetByEmail(dto.Email))
                .Returns((User?)null);

            var result = _controller.Login(dto);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }
    }
}
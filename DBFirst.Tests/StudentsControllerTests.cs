using DBFirst.Controllers;
using DBFirst.DTOs;
using DBFirst.Models;
using DBFirst.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Reflection;
using Moq;
using Xunit;

namespace DBFirst.Tests
{
    public class StudentsControllerTests
    {
        private readonly Mock<IStudentRepository> _repository;
        private readonly StudentsController _controller;

        public StudentsControllerTests()
        {
            _repository = new Mock<IStudentRepository>();

            _controller = new StudentsController(
                _repository.Object
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Role, "Teacher")
            };

            _controller.ControllerContext =
                new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(
                            new ClaimsIdentity(claims, "Test")
                        )
                    }
                };
        }

        [Fact]
        public void StudentCRUD_ValidOperations_ReturnOk()
        {
            var dto = new StudentDto
            {
                Name = "Test Student",
                DateOfBirth = new DateOnly(2005, 6, 15),
                Email = "student@test.com",
                Department = "Computer Science",
                YearOfStudy = 3
            };

            _repository.Setup(r => r.Create(It.IsAny<Student>()))
                .Returns(true);

            _repository.Setup(r => r.GetById(1))
                .Returns(new Student
                {
                    StudentId = 1,
                    Name = dto.Name
                });

            _repository.Setup(r => r.Update(It.IsAny<Student>()))
                .Returns(true);

            _repository.Setup(r => r.Delete(1))
                .Returns(true);

            Assert.IsType<OkObjectResult>(
                _controller.Create(dto));

            Assert.IsType<OkObjectResult>(
                _controller.GetById(1));

            Assert.IsType<OkObjectResult>(
                _controller.Update(1, dto));

            Assert.IsType<OkObjectResult>(
                _controller.Delete(1));
        }

        [Fact]
        public void GetAll_RepositoryException_Returns500()
        {
            _repository.Setup(r => r.GetAll())
                .Throws(new Exception("Database error"));

            var result = Assert.IsType<ObjectResult>(
                _controller.GetAll()
            );

            Assert.Equal(500, result.StatusCode);
        }

        [Fact]
        public void WriteOperations_RequireTeacherRole()
        {
            string[] methods =
            {
                "Create",
                "Update",
                "Delete"
            };

            foreach (string method in methods)
            {
                var attribute = typeof(StudentsController)
                    .GetMethod(method)!
                    .GetCustomAttribute<AuthorizeAttribute>();

                Assert.NotNull(attribute);
                Assert.Equal("Teacher", attribute!.Roles);
            }
        }
    }
}
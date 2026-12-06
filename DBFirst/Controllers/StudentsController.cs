using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using DBFirst.DTOs;
using DBFirst.Models;
using DBFirst.Repositories;

namespace DBFirst.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student,Teacher")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentsController(
            IStudentRepository repository)
        {
            _repository = repository;
        }

        // READ ALL STUDENTS
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var students = _repository.GetAll();

                return Ok(students.Select(s => new
                {
                    s.StudentId,
                    s.Name,
                    s.DateOfBirth,
                    s.Email,
                    s.Department,
                    s.YearOfStudy,
                    s.CreatedBy,
                    s.CreatedAt,
                    s.UpdatedAt
                }));
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to retrieve students"
                });
            }
        }

        // READ STUDENT BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var student = _repository.GetById(id);

                if (student == null)
                {
                    return NotFound(new
                    {
                        message = "Student not found"
                    });
                }

                return Ok(new
                {
                    student.StudentId,
                    student.Name,
                    student.DateOfBirth,
                    student.Email,
                    student.Department,
                    student.YearOfStudy,
                    student.CreatedBy,
                    student.CreatedAt,
                    student.UpdatedAt
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to retrieve student"
                });
            }
        }

        // CREATE STUDENT
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public IActionResult Create(StudentDto dto)
        {
            try
            {
                var userId = User.FindFirst(
                    ClaimTypes.NameIdentifier
                )?.Value;

                if (!int.TryParse(userId, out int createdBy))
                {
                    return Unauthorized();
                }

                var student = new Student
                {
                    Name = dto.Name,
                    DateOfBirth = dto.DateOfBirth!.Value,
                    Email = dto.Email,
                    Department = dto.Department,
                    YearOfStudy = dto.YearOfStudy,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.Now
                };

                bool result = _repository.Create(student);

                if (!result)
                {
                    return BadRequest(new
                    {
                        message = "Unable to create student"
                    });
                }

                return Ok(new
                {
                    message = "Student created successfully"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to create student"
                });
            }
        }

        // UPDATE STUDENT
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public IActionResult Update(int id, StudentDto dto)
        {
            try
            {
                var student = new Student
                {
                    StudentId = id,
                    Name = dto.Name,
                    DateOfBirth = dto.DateOfBirth!.Value,
                    Email = dto.Email,
                    Department = dto.Department,
                    YearOfStudy = dto.YearOfStudy
                };

                bool result = _repository.Update(student);

                if (!result)
                {
                    return NotFound(new
                    {
                        message = "Student not found"
                    });
                }

                return Ok(new
                {
                    message = "Student updated successfully"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to update student"
                });
            }
        }

        // DELETE STUDENT
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public IActionResult Delete(int id)
        {
            try
            {
                bool result = _repository.Delete(id);

                if (!result)
                {
                    return NotFound(new
                    {
                        message = "Student not found"
                    });
                }

                return Ok(new
                {
                    message = "Student deleted successfully"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to delete student"
                });
            }
        }
    }
}
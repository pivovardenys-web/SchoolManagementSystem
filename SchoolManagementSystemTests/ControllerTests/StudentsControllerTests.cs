using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolManagementSystem.Controllers;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystemTests.ControllerTests
{
    public class StudentsControllerTests
    {
        private readonly Mock<IStudentService> _serviceMock = new();
        private readonly StudentsController _controller;

        public StudentsControllerTests()
        {
            _controller = new StudentsController(_serviceMock.Object);
        }

        [Fact]
        public void GetAll_ReturnsOkWithStudents()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, FirstName = "Денис", LastName = "Півовар" },
                new Student { Id = 2, FirstName = "Анна", LastName = "Коваль" }
            };
            _serviceMock.Setup(s => s.GetAll()).Returns(students);

            var result = _controller.GetAll() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(students, result.Value);
        }

        [Fact]
        public void GetById_ExistingStudent_ReturnsOk()
        {
            var student = new Student { Id = 1, FirstName = "Денис", LastName = "Півовар" };
            _serviceMock.Setup(s => s.GetById(1)).Returns(student);

            var result = _controller.Get(1) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(student, result.Value);
        }
    }
}
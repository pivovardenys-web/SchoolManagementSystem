using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolManagementSystem.Controllers;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystemTests.ControllerTests
{

    public class TeachersControllerTests
    {
        private readonly Mock<ITeacherService> _serviceMock = new();
        private readonly TeachersController _controller;

        public TeachersControllerTests()
        {
            _controller = new TeachersController(_serviceMock.Object);
        }

        [Fact]
        public void GetAll_ReturnsOkWithTeachers()
        {
            var teachers = new List<Teacher>
            {
                new Teacher { Id = 1, FirstName = "Іван", LastName = "Франко" },
                new Teacher { Id = 2, FirstName = "Леся", LastName = "Українка" }
            };
            _serviceMock.Setup(s => s.GetAll()).Returns(teachers);

            var result = _controller.GetAll() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(teachers, result.Value);
        }

        [Fact]
        public void GetById_ExistingTeacher_ReturnsOk()
        {
            var teacher = new Teacher { Id = 1, FirstName = "Іван", LastName = "Франко" };
            _serviceMock.Setup(s => s.GetById(1)).Returns(teacher);

            var result = _controller.Get(1) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(teacher, result.Value);
        }
    }
}
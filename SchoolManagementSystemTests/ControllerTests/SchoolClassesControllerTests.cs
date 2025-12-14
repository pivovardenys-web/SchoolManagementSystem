using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolManagementSystem.Controllers;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystemTests.ControllerTests
{
    public class SchoolClassesControllerTests
    {
        private readonly Mock<ISchoolClassService> _serviceMock = new();
        private readonly SchoolClassesController _controller;

        public SchoolClassesControllerTests()
        {
            _controller = new SchoolClassesController(_serviceMock.Object);
        }

        [Fact]
        public void GetAll_ReturnsOkWithClasses()
        {
            var classes = new List<SchoolClass>
            {
                new SchoolClass { Id = 1, Name = "1-А" },
                new SchoolClass { Id = 2, Name = "2-Б" }
            };
            _serviceMock.Setup(s => s.GetAll()).Returns(classes);

            var result = _controller.GetAll() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(classes, result.Value);
        }

        [Fact]
        public void GetById_ExistingClass_ReturnsOk()
        {
            var schoolClass = new SchoolClass { Id = 1, Name = "1-А" };
            _serviceMock.Setup(s => s.GetById(1)).Returns(schoolClass);

            var result = _controller.Get(1) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(schoolClass, result.Value);
        }
    }
}
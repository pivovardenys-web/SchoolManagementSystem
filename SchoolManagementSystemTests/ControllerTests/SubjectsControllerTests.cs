using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolManagementSystem.Controllers;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystemTests.ControllerTests
{
    public class SubjectsControllerTests
    {
        private readonly Mock<ISubjectService> _serviceMock = new();
        private readonly SubjectsController _controller;

        public SubjectsControllerTests()
        {
            _controller = new SubjectsController(_serviceMock.Object);
        }

        [Fact]
        public void GetAll_ReturnsOkWithSubjects()
        {
            var subjects = new List<Subject>
            {
                new Subject { Id = 1, Name = "Математика" },
                new Subject { Id = 2, Name = "Фізика" }
            };
            _serviceMock.Setup(s => s.GetAll()).Returns(subjects);

            var result = _controller.GetAll() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(subjects, result.Value);
        }

        [Fact]
        public void GetById_ExistingSubject_ReturnsOk()
        {
            var subject = new Subject { Id = 1, Name = "Математика" };
            _serviceMock.Setup(s => s.GetById(1)).Returns(subject);

            var result = _controller.Get(1) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(subject, result.Value);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using StudentManagementSystem.Api.Data.Repositories;
using StudentManagementSystem.Api.Models;
using StudentManagementSystem.Api.Services;
using Xunit;

namespace StudentManagementSystem.Tests.UnitTests
{
    public class TeacherServiceTests
    {
        private readonly Mock<ITeacherRepository> _mockRepo;
        private readonly TeacherService _teacherService;

        public TeacherServiceTests()
        {
            _mockRepo = new Mock<ITeacherRepository>();
            _teacherService = new TeacherService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllTeachersAsync_ReturnsAllTeachers()
        {
            // Arrange
            var teachers = new List<Teacher>
            {
                new Teacher { Id = 1, Name = "Dr. Alice", Age = 35, Specialization = "Mathematics" },
                new Teacher { Id = 2, Name = "Prof. Bob", Age = 42, Specialization = "Physics" }
            };
            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(teachers);

            // Act
            var result = await _teacherService.GetAllTeachersAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, t => t.Name == "Dr. Alice");
        }

        [Fact]
        public async Task AddTeacherAsync_CallsRepoAdd()
        {
            // Arrange
            var newTeacher = new Teacher { Name = "Dr. Charlie", Age = 38, Specialization = "Chemistry" };
            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Teacher>())).ReturnsAsync((Teacher t) => { t.Id = 3; return t; });

            // Act
            var createdTeacher = await _teacherService.AddTeacherAsync(newTeacher);

            // Assert
            Assert.Equal(3, createdTeacher.Id);
            Assert.Equal("Dr. Charlie", createdTeacher.Name);
            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Teacher>()), Times.Once);
        }

        [Fact]
        public async Task GetTeacherByIdAsync_ReturnsCorrectTeacher()
        {
            // Arrange
            var teacher = new Teacher { Id = 1, Name = "Dr. Alice", Age = 35 };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(teacher);

            // Act
            var result = await _teacherService.GetTeacherByIdAsync(1);

            // Assert
            Assert.Equal("Dr. Alice", result.Name);
        }

        [Fact]
        public async Task UpdateTeacherAsync_CallsRepoUpdate()
        {
            // Arrange
            var teacher = new Teacher { Id = 1, Name = "Dr. Alice", Age = 35 };

            // Act
            await _teacherService.UpdateTeacherAsync(teacher);

            // Assert
            _mockRepo.Verify(repo => repo.UpdateAsync(teacher), Times.Once);
        }

        [Fact]
        public async Task DeleteTeacherAsync_CallsRepoDelete()
        {
            // Arrange
            var teacherId = 1;

            // Act
            await _teacherService.DeleteTeacherAsync(teacherId);

            // Assert
            _mockRepo.Verify(repo => repo.DeleteAsync(teacherId), Times.Once);
        }
    }
}
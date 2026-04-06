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
    public class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> _mockRepo;
        private readonly StudentService _studentService;

        public StudentServiceTests()
        {
            _mockRepo = new Mock<IStudentRepository>();
            _studentService = new StudentService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllStudentsAsync_ReturnsAllStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Alice", Age = 20 },
                new Student { Id = 2, Name = "Bob", Age = 22 }
            };
            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(students);

            // Act
            var result = await _studentService.GetAllStudentsAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, s => s.Name == "Alice");
        }

        [Fact]
        public async Task AddStudentAsync_CallsRepoAdd()
        {
            // Arrange
            var newStudent = new Student { Name = "Charlie", Age = 21 };
            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Student>())).ReturnsAsync((Student s) => { s.Id = 3; return s; });

            // Act
            var createdStudent = await _studentService.AddStudentAsync(newStudent);

            // Assert
            Assert.NotNull(createdStudent);
            Assert.Equal(3, createdStudent.Id);
            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Student>()), Times.Once);
        }
    }
}

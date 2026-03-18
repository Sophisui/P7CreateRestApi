using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Implementations;
using Xunit;

namespace P7CreateRestApi.Tests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly UserService _service;

        public UserServiceTests()
        {
            _mockRepository = new Mock<IUserRepository>();
            _service = new UserService(_mockRepository.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Id = "1", UserName = "user1", Fullname = "User One", Role = "Admin" },
                new User { Id = "2", UserName = "user2", Fullname = "User Two", Role = "User" }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).Returns(users);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void GetByStringId_ShouldReturnUser_WhenExists()
        {
            // Arrange
            var user = new User { Id = "1", UserName = "user1", Fullname = "User One", Role = "Admin" };
            _mockRepository.Setup(r => r.GetByIdAsync("1")).Returns(user);

            // Act
            var result = _service.GetByStringId("1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("user1", result.Username);
            Assert.Equal("User One", result.Fullname);
        }

        [Fact]
        public void GetByStringId_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync("999")).Returns((User?)null);

            // Act
            var result = _service.GetByStringId("999");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedUser()
        {
            // Arrange
            var dto = new CreateUserDTO
            {
                Username = "newuser",
                Password = "Password1!",
                Fullname = "New User",
                Role = "User"
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<User>()))
                .Returns((User u) => u);

            // Act
            var result = _service.Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("newuser", result.Username);
            Assert.Equal("New User", result.Fullname);
        }

        [Fact]
        public void UpdateByStringId_ShouldReturnUpdatedUser_WhenExists()
        {
            // Arrange
            var existing = new User { Id = "1", UserName = "olduser", Fullname = "Old User", Role = "User" };
            var dto = new UpdateUserDTO
            {
                Username = "newuser",
                Password = "Password1!",
                Fullname = "New User",
                Role = "Admin"
            };

            _mockRepository.Setup(r => r.GetByIdAsync("1")).Returns(existing);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<User>()))
                .Returns((User u) => u);

            // Act
            var result = _service.UpdateByStringId("1", dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("newuser", result.Username);
            Assert.Equal("New User", result.Fullname);
            Assert.Equal("Admin", result.Role);
        }

        [Fact]
        public void UpdateByStringId_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync("999")).Returns((User?)null);

            // Act
            var result = _service.UpdateByStringId("999", new UpdateUserDTO());

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void DeleteByStringId_ShouldCallRepository()
        {
            // Arrange
            _mockRepository.Setup(r => r.DeleteAsync("1"));

            // Act
            _service.DeleteByStringId("1");

            // Assert
            _mockRepository.Verify(r => r.DeleteAsync("1"), Times.Once);
        }
    }
}
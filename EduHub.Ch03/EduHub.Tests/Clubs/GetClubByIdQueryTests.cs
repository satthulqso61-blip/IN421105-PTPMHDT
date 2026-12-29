using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class GetClubByIdQueryTests
{
    [Fact]
    public async Task GetClubById_WhenIdDoesNotExist_ReturnsNull()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(nonExistentId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Club?)null);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(nonExistentId));

        // Assert
        Assert.Null(result);
        mockRepo.Verify(r => r.GetByIdAsync(nonExistentId, It.IsAny<CancellationToken>()), Times.Once);
    }
}

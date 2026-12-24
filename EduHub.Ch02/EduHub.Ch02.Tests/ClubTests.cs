using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests;

public class ClubTests
{
    [Fact]
    public void Create_WithValidData_SetsPropertiesAndHasRoom()
    {
        // Arrange
        const string name = "CLB Lập trình & AI";
        const string description = "Nghiên cứu phần mềm";

        // Act
        var club = Club.Create(name, description);

        // Assert
        Assert.NotEqual(Guid.Empty, club.Id);
        Assert.Equal(name, club.Name);
        Assert.Equal(description, club.Description);
        Assert.Equal(Club.DefaultMaxMembers, club.MaxMembers);
        Assert.Empty(club.MemberIds);
        Assert.True(club.HasRoom());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenNameIsEmptyOrWhitespace_ThrowsArgumentException(string invalidName)
    {
        // Arrange
        const string description = "Mô tả hợp lệ";

        // Act
        var action = () => Club.Create(invalidName, description);

        // Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void HasRoom_WithBoundaryMemberCounts_ReturnsExpectedResult(int currentMemberCount, bool expectedHasRoom)
    {
        // Arrange
        var club = Club.Create("CLB Học thuật");
        for (int i = 0; i < currentMemberCount; i++)
            club.AddMember(Guid.NewGuid());

        // Act
        var actualHasRoom = club.HasRoom();

        // Assert
        Assert.Equal(expectedHasRoom, actualHasRoom);
    }

    [Fact]
    public void AddMember_WhenClubIsFull_ThrowsInvalidOperationException()
    {
        // Arrange
        var club = Club.Create("CLB Thể thao");
        for (int i = 0; i < Club.DefaultMaxMembers; i++)
            club.AddMember(Guid.NewGuid());
        var extraMemberId = Guid.NewGuid();

        // Act
        var action = () => club.AddMember(extraMemberId);

        // Assert
        Assert.Throws<InvalidOperationException>(action);
    }

    [Fact]
    public void AddMember_WhenMemberAlreadyExists_ThrowsInvalidOperationException()
    {
        // Arrange
        var club = Club.Create("CLB Truyền thông");
        var memberId = Guid.NewGuid();
        club.AddMember(memberId);

        // Act
        var action = () => club.AddMember(memberId);

        // Assert
        Assert.Throws<InvalidOperationException>(action);
    }
}

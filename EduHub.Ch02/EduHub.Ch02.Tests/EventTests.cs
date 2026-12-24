using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests;

public class EventTests
{
    [Fact]
    public void Create_WhenEventDateIsInPast_ThrowsArgumentException()
    {
        // Arrange
        var clubId = Guid.NewGuid();
        var pastDate = DateTime.Now.AddDays(-1);

        // Act
        var action = () => Event.Create(clubId, "Sự kiện quá hạn", pastDate, "Phòng A101");

        // Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Register_WithValidMember_AddsMemberToRegisteredList()
    {
        // Arrange
        var clubEvent = Event.Create(
            Guid.NewGuid(),
            "Workshop SOLID",
            DateTime.Now.AddDays(7),
            "Hội trường A");
        var memberId = Guid.NewGuid();

        // Act
        clubEvent.Register(memberId);

        // Assert
        Assert.True(clubEvent.IsRegistered(memberId));
        Assert.Single(clubEvent.RegisteredMemberIds);
    }

    [Fact]
    public void CheckIn_WhenMemberIsRegistered_AddsMemberToCheckedInList()
    {
        // Arrange
        var clubEvent = Event.Create(
            Guid.NewGuid(),
            "Tech Talk .NET",
            DateTime.Now.AddDays(5),
            "Phòng B202");
        var memberId = Guid.NewGuid();
        clubEvent.Register(memberId);

        // Act
        clubEvent.CheckIn(memberId);

        // Assert
        Assert.True(clubEvent.IsCheckedIn(memberId));
        Assert.Single(clubEvent.CheckedInMemberIds);
    }

    [Fact]
    public void CheckIn_WhenMemberIsNotRegistered_ThrowsInvalidOperationException()
    {
        // Arrange
        var clubEvent = Event.Create(
            Guid.NewGuid(),
            "Seminar Kiến trúc Phần mềm",
            DateTime.Now.AddDays(10),
            "Hội trường B");
        var unregisteredMemberId = Guid.NewGuid();

        // Act
        var action = () => clubEvent.CheckIn(unregisteredMemberId);

        // Assert
        Assert.Throws<InvalidOperationException>(action);
    }

    [Fact]
    public void CheckIn_WhenMemberAlreadyCheckedIn_ThrowsInvalidOperationException()
    {
        // Arrange
        var clubEvent = Event.Create(
            Guid.NewGuid(),
            "Hackathon Mùa Đông",
            DateTime.Now.AddDays(14),
            "Tòa nhà Innovation");
        var memberId = Guid.NewGuid();
        clubEvent.Register(memberId);
        clubEvent.CheckIn(memberId);

        // Act
        var action = () => clubEvent.CheckIn(memberId);

        // Assert
        Assert.Throws<InvalidOperationException>(action);
    }
}

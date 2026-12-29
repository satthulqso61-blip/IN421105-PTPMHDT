using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        var ev = Event.Create("Workshop .NET 10", Guid.NewGuid(), DateTime.UtcNow.AddDays(7), capacity: 10);

        var eventRepo = new Mock<IEventRepository>();
        var registrationRepo = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        eventRepo.Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(ev);
        registrationRepo.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);
        registrationRepo.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(false);
        registrationRepo.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(2);
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
           .ReturnsAsync(1);

        var handler = new RegisterForEventCommandHandler(
            eventRepo.Object, registrationRepo.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act
        var result = await handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(memberId, result.MemberId);
        Assert.Equal(ev.Id, result.EventId);
        registrationRepo.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        var eventId = Guid.NewGuid();

        var eventRepo = new Mock<IEventRepository>();
        var registrationRepo = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        eventRepo.Setup(r => r.GetByIdAsync(eventId, It.IsAny<CancellationToken>()))
                 .ReturnsAsync((Event?)null);

        var handler = new RegisterForEventCommandHandler(
            eventRepo.Object, registrationRepo.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.HandleAsync(new RegisterForEventCommand(memberId, eventId)));
        registrationRepo.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        var ev = Event.Create("Hackathon nhỏ", Guid.NewGuid(), DateTime.UtcNow.AddDays(14), capacity: 2);

        var eventRepo = new Mock<IEventRepository>();
        var registrationRepo = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        eventRepo.Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(ev);
        registrationRepo.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);
        registrationRepo.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);

        var handler = new RegisterForEventCommandHandler(
            eventRepo.Object, registrationRepo.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        registrationRepo.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        var ev = Event.Create("Hackathon nhỏ", Guid.NewGuid(), DateTime.UtcNow.AddDays(14), capacity: 2);

        var eventRepo = new Mock<IEventRepository>();
        var registrationRepo = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        eventRepo.Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(ev);
        registrationRepo.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);
        registrationRepo.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(false);
        registrationRepo.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(2);

        var handler = new RegisterForEventCommandHandler(
            eventRepo.Object, registrationRepo.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        registrationRepo.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}

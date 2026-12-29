using EduHub.Application.Common;
using EduHub.Application.Dtos;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduHub.Application.Registrations;

public record RegisterForEventCommand(Guid MemberId, Guid EventId);

public class RegisterForEventCommandHandler(IEventRepository events, IRegistrationRepository registrations,
    IUnitOfWork uow, ILogger<RegisterForEventCommandHandler> logger)
{
    public async Task<RegistrationDto> HandleAsync(RegisterForEventCommand command, CancellationToken ct = default)
    {
        var ev = await events.GetByIdAsync(command.EventId, ct)
            ?? throw new NotFoundException($"Sự kiện {command.EventId} không tồn tại.");

        if (!await registrations.MemberExistsAsync(command.MemberId, ct))
            throw new NotFoundException($"Thành viên {command.MemberId} không tồn tại.");

        if (await registrations.ExistsAsync(command.MemberId, command.EventId, ct))
            throw new ConflictException($"Thành viên {command.MemberId} đã đăng ký sự kiện {command.EventId}.");

        var activeCount = await registrations.CountActiveByEventIdAsync(command.EventId, ct);
        if (ev.IsFull(activeCount))
        {
            logger.LogWarning(
                "Từ chối đăng ký vì sự kiện {EventId} đã đầy ({ActiveCount}/{Capacity}) cho thành viên {MemberId}",
                ev.Id, activeCount, ev.Capacity, command.MemberId);
            throw new BusinessRuleException("Sự kiện đã đạt giới hạn.");
        }

        var registration = Registration.Create(command.MemberId, command.EventId);
        registrations.Add(registration);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation(
            "Đăng ký thành công {RegistrationId}: thành viên {MemberId} -> sự kiện {EventId}",
            registration.Id, command.MemberId, command.EventId);

        return registration.ToDto();
    }
}

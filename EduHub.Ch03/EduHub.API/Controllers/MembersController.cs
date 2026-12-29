using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

/// <summary>Quản lý thành viên thuộc từng câu lạc bộ (nested route api/clubs/{clubId}/members).</summary>
[ApiController]
[Route("api/clubs/{clubId:guid}/members")]
public class MembersController : ControllerBase
{
    // Giữ quan hệ clubId <-> memberId trong bộ nhớ vì entity Member ở starter Ch03 chưa có cột ClubId.
    private static readonly Dictionary<Guid, HashSet<Guid>> _clubMembers = new();
    private static readonly object _lock = new();

    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;

    public MembersController(IClubRepository clubRepository, IMemberRepository memberRepository)
    {
        _clubRepository = clubRepository;
        _memberRepository = memberRepository;
    }

    /// <summary>Lấy danh sách thành viên của một câu lạc bộ.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Member>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllByClub(Guid clubId, CancellationToken ct)
    {
        var club = await _clubRepository.GetByIdAsync(clubId, ct);
        if (club is null)
            return NotFound(new { message = $"Không tìm thấy CLB {clubId}." });

        List<Guid> memberIds;
        lock (_lock)
        {
            memberIds = _clubMembers.TryGetValue(clubId, out var ids)
                ? ids.ToList()
                : [];
        }

        var allMembers = await _memberRepository.GetAllAsync(ct);
        var members = allMembers.Where(m => memberIds.Contains(m.Id));
        return Ok(members);
    }

    /// <summary>Lấy chi tiết một thành viên trong câu lạc bộ.</summary>
    [HttpGet("{memberId:guid}")]
    [ProducesResponseType(typeof(Member), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid clubId, Guid memberId, CancellationToken ct)
    {
        var club = await _clubRepository.GetByIdAsync(clubId, ct);
        if (club is null)
            return NotFound(new { message = $"Không tìm thấy CLB {clubId}." });

        bool belongsToClub;
        lock (_lock)
        {
            belongsToClub = _clubMembers.TryGetValue(clubId, out var ids) && ids.Contains(memberId);
        }

        if (!belongsToClub)
            return NotFound(new { message = $"Không tìm thấy thành viên {memberId} trong CLB {clubId}." });

        var member = await _memberRepository.GetByIdAsync(memberId, ct);
        return member is null ? NotFound() : Ok(member);
    }

    /// <summary>Thêm thành viên mới vào câu lạc bộ.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Member), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddMember(
        Guid clubId,
        [FromBody] CreateMemberRequest request,
        CancellationToken ct)
    {
        var club = await _clubRepository.GetByIdAsync(clubId, ct);
        if (club is null)
            return NotFound(new { message = $"Không tìm thấy CLB {clubId}." });

        if (string.IsNullOrWhiteSpace(request.StudentId))
            return BadRequest(new { message = "MSSV không được để trống." });

        try
        {
            var member = await _memberRepository.GetByEmailAsync(request.Email, ct);
            if (member is null)
            {
                member = Member.Create(request.StudentId.Trim(), request.Name.Trim(), request.Email.Trim());
                await _memberRepository.AddAsync(member, ct);
            }

            lock (_lock)
            {
                if (!_clubMembers.TryGetValue(clubId, out var ids))
                {
                    ids = [];
                    _clubMembers[clubId] = ids;
                }

                if (!ids.Add(member.Id))
                    return BadRequest(new { message = $"Thành viên với email '{member.Email}' đã thuộc CLB này." });
            }

            return CreatedAtAction(nameof(GetById), new { clubId, memberId = member.Id }, member);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Xoá thành viên khỏi câu lạc bộ.</summary>
    [HttpDelete("{memberId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMember(Guid clubId, Guid memberId, CancellationToken ct)
    {
        var club = await _clubRepository.GetByIdAsync(clubId, ct);
        if (club is null)
            return NotFound(new { message = $"Không tìm thấy CLB {clubId}." });

        bool removed;
        lock (_lock)
        {
            removed = _clubMembers.TryGetValue(clubId, out var ids) && ids.Remove(memberId);
        }

        if (!removed)
            return NotFound(new { message = $"Không tìm thấy thành viên {memberId} trong CLB {clubId}." });

        return NoContent();
    }
}

/// <summary>Dữ liệu client gửi lên khi thêm thành viên vào CLB.</summary>
public record CreateMemberRequest(string StudentId, string Name, string Email);

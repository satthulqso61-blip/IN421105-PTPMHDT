namespace EduHub.Ch02.Domain;

public sealed class Member
{
    public Guid Id { get; private set; }
    public string StudentId { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime JoinedAt { get; private set; }

    private Member(
        Guid id,
        string studentId,
        string fullName,
        string email,
        string phoneNumber,
        bool isActive,
        DateTime joinedAt)
    {
        Id = id;
        StudentId = studentId;
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        IsActive = isActive;
        JoinedAt = joinedAt;
    }

    public static Member Create(string studentId, string fullName, string email, string phoneNumber = "")
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("MSSV không được để trống.", nameof(studentId));

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Họ tên thành viên không được để trống.", nameof(fullName));

        ValidateEmail(email);

        return new Member(
            Guid.NewGuid(),
            studentId.Trim().ToUpperInvariant(),
            fullName.Trim(),
            email.Trim(),
            phoneNumber?.Trim() ?? string.Empty,
            isActive: true,
            joinedAt: DateTime.Now);
    }

    public void UpdateContact(string email, string phoneNumber)
    {
        ValidateEmail(email);
        Email = email.Trim();
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
    }

    public void Deactivate() => IsActive = false;

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email không được để trống.", nameof(email));

        var trimmed = email.Trim();
        var atIndex = trimmed.IndexOf('@');
        if (atIndex <= 0 || atIndex == trimmed.Length - 1 || !trimmed[(atIndex + 1)..].Contains('.'))
            throw new ArgumentException("Định dạng email không hợp lệ.", nameof(email));
    }
}

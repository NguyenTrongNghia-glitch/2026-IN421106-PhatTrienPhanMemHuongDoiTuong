using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

public record CreateClubCommand(string Name, string Description);

public class CreateClubCommandHandler
{
    private const int MaxNameLength = 50;
    private readonly IClubRepository _repository;

    public CreateClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public async Task<Club> HandleAsync(CreateClubCommand command, CancellationToken ct = default)
    {
        // Cắt khoảng trắng đầu/cuối trước khi kiểm tra
        var name = command.Name?.Trim();

         // 4a: tên rỗng hoặc toàn khoảng trắng
        if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Tên câu lạc bộ không được để trống.");

         // 4b: tên quá 50 ký tự
        if (name.Length > MaxNameLength)
        throw new ArgumentException($"Tên câu lạc bộ tối đa {MaxNameLength} ký tự.");

        // 4c: tạo entity bằng factory method của Domain, rồi lưu
        var club = Club.Create(name, command.Description ?? string.Empty);
        await _repository.AddAsync(club, ct);

         // 4d: trả về club vừa tạo
        return club;
    }
}

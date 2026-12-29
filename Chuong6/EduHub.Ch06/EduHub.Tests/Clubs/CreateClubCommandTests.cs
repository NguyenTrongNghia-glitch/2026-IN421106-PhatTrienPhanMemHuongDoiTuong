using System.ComponentModel.DataAnnotations;
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    private readonly Mock<IClubRepository> _repo = new();
    private CreateClubCommandHandler Handler() => new(_repo.Object);

    [Fact]
    public async Task CreateClub_WithValidName_SavesAndReturnsClub()
    {
        // Act
        var club = await Handler().HandleAsync(new CreateClubCommand("  CLB Lập trình  ", "IT"));

        // Assert: tên được cắt khoảng trắng và CLB được lưu đúng 1 lần
        club.Name.Should().Be("CLB Lập trình");
        club.Description.Should().Be("IT");
        _repo.Verify(r => r.AddAsync(club, default), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateClub_WhenNameEmpty_ThrowsValidationException(string name)
    {
        var act = () => Handler().HandleAsync(new CreateClubCommand(name, null));

        await act.Should().ThrowAsync<ValidationException>();
        _repo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }
}

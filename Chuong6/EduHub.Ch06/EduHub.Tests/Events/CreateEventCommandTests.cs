using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IClubRepository> _clubs = new();
    private readonly Club _club = Club.Create("CLB Lập trình");

    public CreateEventCommandTests() =>
        _clubs.Setup(r => r.GetByIdAsync(_club.Id, default)).ReturnsAsync(_club);

    private CreateEventCommandHandler Handler() => new(_events.Object, _clubs.Object);

    private CreateEventCommand Command(Guid clubId, int capacity) =>
        new(clubId, "Workshop Docker", capacity, new DateTime(2027, 1, 15, 8, 0, 0, DateTimeKind.Utc));

    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        var ev = await Handler().HandleAsync(Command(_club.Id, 30));

        ev.ClubId.Should().Be(_club.Id);
        ev.Name.Should().Be("Workshop Docker");
        ev.Capacity.Should().Be(30);
        _events.Verify(r => r.AddAsync(ev, default), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task CreateEvent_WithNonPositiveCapacity_ThrowsException(int capacity)
    {
        var act = () => Handler().HandleAsync(Command(_club.Id, capacity));

        await act.Should().ThrowAsync<ArgumentException>();
        _events.Verify(r => r.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        // Mock chưa Setup cho Guid này nên trả về null
        var act = () => Handler().HandleAsync(Command(Guid.NewGuid(), 30));

        await act.Should().ThrowAsync<KeyNotFoundException>();
        _events.Verify(r => r.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }
}

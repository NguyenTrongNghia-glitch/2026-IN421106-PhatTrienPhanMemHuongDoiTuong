using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _regs = new();
    private readonly Event _event = Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(1), 2);
    private readonly Guid _memberId = Guid.NewGuid();

    public RegisterForEventTests() =>
        _events.Setup(r => r.GetByIdAsync(_event.Id, default)).ReturnsAsync(_event);

    private Task<Registration> Register(Guid eventId) =>
        new RegisterForEventCommandHandler(_events.Object, _regs.Object)
            .HandleAsync(new RegisterForEventCommand(eventId, _memberId));

    private void VerifyNothingSaved() =>
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), default), Times.Never);

    [Fact]
    public async Task Register_WhenEventNotFull_CreatesRegistration()
    {
        _regs.Setup(r => r.CountByEventAsync(_event.Id, default)).ReturnsAsync(1);

        var reg = await Register(_event.Id);

        reg.MemberId.Should().Be(_memberId);
        reg.EventId.Should().Be(_event.Id);
        reg.Status.Should().Be("Confirmed");
        _regs.Verify(r => r.AddAsync(reg, default), Times.Once);
    }

    [Fact]
    public async Task Register_WhenEventFull_ThrowsException()
    {
        _regs.Setup(r => r.CountByEventAsync(_event.Id, default)).ReturnsAsync(_event.Capacity);

        var act = () => Register(_event.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*đủ chỗ*");
        VerifyNothingSaved();
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsException()
    {
        _regs.Setup(r => r.ExistsAsync(_event.Id, _memberId, default)).ReturnsAsync(true);

        var act = () => Register(_event.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*đã đăng ký*");
        VerifyNothingSaved();
    }

    [Fact]
    public async Task Register_WhenEventNotFound_ThrowsKeyNotFound()
    {
        var act = () => Register(Guid.NewGuid());

        await act.Should().ThrowAsync<KeyNotFoundException>();
        VerifyNothingSaved();
    }
}

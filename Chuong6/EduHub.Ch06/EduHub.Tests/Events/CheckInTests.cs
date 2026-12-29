using EduHub.Domain.Entities;
using FluentAssertions;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    private static readonly DateTime Now = new(2027, 1, 15, 8, 0, 0, DateTimeKind.Utc);
    private readonly CheckIn _checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());

    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        _checkIn.Verify(Now);

        _checkIn.IsVerified.Should().BeTrue();
        _checkIn.CheckedInAt.Should().Be(Now);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        _checkIn.Verify(Now);

        var act = () => _checkIn.Verify(Now.AddMinutes(5));

        act.Should().Throw<InvalidOperationException>();
        _checkIn.CheckedInAt.Should().Be(Now); // lần hai không được ghi đè giờ check-in
    }
}

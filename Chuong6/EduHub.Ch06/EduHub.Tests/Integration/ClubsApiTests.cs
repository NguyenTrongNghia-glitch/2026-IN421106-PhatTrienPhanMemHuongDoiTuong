using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EduHub.Tests.Integration;

/// <summary>
/// Không đặt connection string -> API dùng EF Core in-memory, không cần PostgreSQL.
/// Secret JWT truyền qua UseSetting; dữ liệu mẫu (admin, member) do DbSeeder tạo khi khởi động.
/// Đăng nhập một lần cho cả lớp test (endpoint /api/auth/login bị rate limit 10 lần/phút).
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public string AdminToken { get; private set; } = "";
    public string MemberToken { get; private set; } = "";

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        => builder.UseSetting("JwtSettings:Secret", "chuoi-bi-mat-chi-dung-cho-test-it-nhat-32-ky-tu");

    public async Task InitializeAsync()
    {
        AdminToken = await LoginAsync("admin@eduhub.local", "Admin@123");
        MemberToken = await LoginAsync("member@eduhub.local", "Member@123");
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    private async Task<string> LoginAsync(string email, string password)
    {
        var res = await CreateClient().PostAsJsonAsync("/api/auth/login", new { email, password });
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await res.Content.ReadFromJsonAsync<LoginBody>())!.AccessToken;
    }

    public HttpClient ClientWith(string? token)
    {
        var client = CreateClient();
        if (token is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private record LoginBody(string AccessToken);
}

public class ClubsApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // factory.ClientWith(null)                  -> client chưa đăng nhập
    // factory.ClientWith(factory.AdminToken)    -> client đã đăng nhập Admin (token lấy sẵn từ tài khoản mẫu)
    // factory.ClientWith(factory.MemberToken)   -> client đã đăng nhập Member

    [Fact]
    public async Task GetClubs_WithToken_Returns200()
    {
        var response = await factory.ClientWith(factory.MemberToken).GetAsync("/api/clubs");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task PostClub_AsAdminWithValidBody_Returns201AndClub()
    {
        var client = factory.ClientWith(factory.AdminToken);

        var response = await client.PostAsJsonAsync("/api/clubs", new { name = "CLB Test", description = "mo ta" });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
        var created = await response.Content.ReadFromJsonAsync<ClubBody>();
        created!.Name.Should().Be("CLB Test");

        // Location phải trỏ đúng CLB vừa tạo
        var fetched = await client.GetFromJsonAsync<ClubBody>(response.Headers.Location);
        fetched.Should().Be(created);
    }

    [Fact]
    public async Task GetClubById_WhenNotExists_Returns404()
    {
        var response = await factory.ClientWith(factory.MemberToken).GetAsync($"/api/clubs/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PostClub_WithEmptyName_Returns400()
    {
        var response = await factory.ClientWith(factory.AdminToken)
            .PostAsJsonAsync("/api/clubs", new { name = "", description = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetClubs_WithoutToken_Returns401()
    {
        var response = await factory.ClientWith(null).GetAsync("/api/clubs");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostClub_AsMember_Returns403()
    {
        var response = await factory.ClientWith(factory.MemberToken)
            .PostAsJsonAsync("/api/clubs", new { name = "CLB Test", description = "" });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Healthz_Always_Returns200()
    {
        var response = await factory.ClientWith(null).GetAsync("/healthz");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private record ClubBody(Guid Id, string Name, string Description);
}

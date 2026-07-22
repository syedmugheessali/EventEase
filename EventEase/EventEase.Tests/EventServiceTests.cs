using EventEase.Data;
using EventEase.Models;
using EventEase.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EventEase.Tests;

public sealed class EventServiceTests : IDisposable
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"eventease-tests-{Guid.NewGuid():N}.db");
    private readonly EventService _service;

    public EventServiceTests()
    {
        var factory = new TestContextFactory(_databasePath);
        using var context = factory.CreateDbContext();
        context.Database.EnsureCreated();
        _service = new EventService(factory);
    }

    [Fact]
    public async Task EventCrudPersistsAndSearchesRecords()
    {
        var created = await _service.SaveEventAsync(new EventItem
        {
            Name = "Developer meetup",
            Description = "A practical event used to verify the database workflow.",
            Date = DateTime.Today.AddDays(10),
            Location = "Karachi",
            Capacity = 80,
        });

        Assert.True(created.Id > 0);
        Assert.Single(await _service.GetEventsAsync("meetup"));

        created.Location = "Online";
        await _service.SaveEventAsync(created);
        Assert.Equal("Online", (await _service.GetEventByIdAsync(created.Id))?.Location);

        await _service.DeleteEventAsync(created.Id);
        Assert.Empty(await _service.GetEventsAsync());
    }

    [Fact]
    public async Task RegistrationRejectsDuplicatesAndCapacityOverflow()
    {
        var item = await _service.SaveEventAsync(new EventItem
        {
            Name = "Small workshop",
            Description = "A capacity-limited event for registration validation.",
            Date = DateTime.Today.AddDays(5),
            Location = "Lab",
            Capacity = 2,
        });
        var registration = new Registration { EventId=item.Id,FullName="Test Attendee",Email="attendee@example.com",Phone="03001234567",NumberOfSeats=2 };
        var saved = await _service.CreateRegistrationAsync(registration);
        Assert.True(saved.Id > 0);

        await Assert.ThrowsAnyAsync<Exception>(() => _service.CreateRegistrationAsync(new Registration { EventId=item.Id,FullName="Duplicate",Email="ATTENDEE@example.com",Phone="03001234567",NumberOfSeats=1 }));
        await Assert.ThrowsAnyAsync<Exception>(() => _service.CreateRegistrationAsync(new Registration { EventId=item.Id,FullName="Overflow",Email="other@example.com",Phone="03001234567",NumberOfSeats=1 }));
    }

    public void Dispose()
    {
        if (File.Exists(_databasePath)) File.Delete(_databasePath);
    }

    private sealed class TestContextFactory(string databasePath) : IDbContextFactory<EventEaseDbContext>
    {
        private readonly DbContextOptions<EventEaseDbContext> _options = new DbContextOptionsBuilder<EventEaseDbContext>().UseSqlite($"Data Source={databasePath};Pooling=False").Options;
        public EventEaseDbContext CreateDbContext() => new(_options);
        public Task<EventEaseDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) => Task.FromResult(CreateDbContext());
    }
}

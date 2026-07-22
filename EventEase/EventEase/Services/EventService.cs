using System.ComponentModel.DataAnnotations;
using EventEase.Data;
using EventEase.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Services;

public class EventService(IDbContextFactory<EventEaseDbContext> contextFactory)
{
    public async Task<List<EventItem>> GetEventsAsync(string search = "")
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var query = context.Events.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(item => item.Name.Contains(term) || item.Location.Contains(term));
        }
        return await query.OrderBy(item => item.Date).ThenBy(item => item.Name).ToListAsync();
    }

    public async Task<EventItem?> GetEventByIdAsync(int id)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        return await context.Events.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
    }

    public async Task<EventItem> SaveEventAsync(EventItem input)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);
        if (input.AttendeesCheckedIn > input.Capacity)
            throw new ValidationException("Capacity cannot be lower than the number already checked in.");

        await using var context = await contextFactory.CreateDbContextAsync();
        if (input.Id == 0)
        {
            context.Events.Add(input);
        }
        else
        {
            var existing = await context.Events.FindAsync(input.Id) ?? throw new KeyNotFoundException("The event no longer exists.");
            existing.Name = input.Name.Trim();
            existing.Description = input.Description.Trim();
            existing.Date = input.Date;
            existing.Location = input.Location.Trim();
            existing.Capacity = input.Capacity;
            input = existing;
        }
        await context.SaveChangesAsync();
        return input;
    }

    public async Task DeleteEventAsync(int id)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var item = await context.Events.FindAsync(id) ?? throw new KeyNotFoundException("The event no longer exists.");
        context.Events.Remove(item);
        await context.SaveChangesAsync();
    }

    public async Task<Registration> CreateRegistrationAsync(Registration registration)
    {
        Validator.ValidateObject(registration, new ValidationContext(registration), validateAllProperties: true);
        await using var context = await contextFactory.CreateDbContextAsync();
        var item = await context.Events.FindAsync(registration.EventId) ?? throw new ValidationException("Select an available event.");
        var duplicate = await context.Registrations.AnyAsync(existing => existing.EventId == registration.EventId && existing.Email.ToLower() == registration.Email.Trim().ToLower());
        if (duplicate) throw new ValidationException("This email is already registered for the selected event.");

        var reservedSeats = await context.Registrations.Where(existing => existing.EventId == registration.EventId).SumAsync(existing => existing.NumberOfSeats);
        if (reservedSeats + registration.NumberOfSeats > item.Capacity)
            throw new ValidationException("There are not enough seats remaining for this registration.");

        registration.FullName = registration.FullName.Trim();
        registration.Email = registration.Email.Trim();
        registration.Phone = registration.Phone.Trim();
        context.Registrations.Add(registration);
        await context.SaveChangesAsync();
        return registration;
    }

    public async Task<List<Registration>> GetRegistrationsAsync(IReadOnlyCollection<int> ids)
    {
        if (ids.Count == 0) return [];
        await using var context = await contextFactory.CreateDbContextAsync();
        return await context.Registrations.AsNoTracking().Include(item => item.Event).Where(item => ids.Contains(item.Id)).OrderByDescending(item => item.CreatedAtUtc).ToListAsync();
    }

    public async Task DeleteRegistrationAsync(int id)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var registration = await context.Registrations.FindAsync(id) ?? throw new KeyNotFoundException("The registration no longer exists.");
        context.Registrations.Remove(registration);
        await context.SaveChangesAsync();
    }

    public async Task<bool> CheckInAttendeeAsync(int eventId)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var item = await context.Events.FindAsync(eventId);
        if (item is null || item.AttendeesCheckedIn >= item.Capacity) return false;
        item.AttendeesCheckedIn++;
        await context.SaveChangesAsync();
        return true;
    }
}

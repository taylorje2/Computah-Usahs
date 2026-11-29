using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Data;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

/// <summary>
/// Repo for tickets.
/// </summary>
public class TicketRepository : ITicketRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Constructor for the ticket repo.
    /// </summary>
    /// <param name="db">The database context.</param>
    public TicketRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Async for reading all tickets in a project.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <returns>The project's tickets.</returns>
    public async Task<ICollection<Ticket>> ReadAllAsync(int projectId)
    {
        return await _db.Tickets.Where(t => t.ProjectId == projectId).Include(t => t.AssignedUser).ToListAsync();
    }

    /// <summary>
    /// Async for reading a ticket by ID.
    /// </summary>
    /// <param name="id">The ticket identifier.</param>
    /// <returns>The matching ticket, or null when it does not exist.</returns>
    public async Task<Ticket?> ReadAsync(int id)
    {
        return await _db.Tickets.Include(t => t.AssignedUser).FirstOrDefaultAsync(t => t.Id == id);
    }

    /// <summary>
    /// Async for creating a ticket.
    /// </summary>
    /// <param name="newTicket">The ticket to create.</param>
    /// <returns>The persisted ticket.</returns>
    public async Task<Ticket> CreateAsync(Ticket newTicket)
    {
        await _db.Tickets.AddAsync(newTicket);
        await _db.SaveChangesAsync();
        return newTicket;
    }

    /// <summary>
    /// Async for assigning or unassigning a user.
    /// </summary>
    /// <param name="id">The ticket identifier.</param>
    /// <param name="userId">The user identifier, or null to unassign.</param>
    /// <returns>True when the ticket was found and updated.</returns>
    public async Task<bool> AssignUserAsync(int id, string? userId)
    {
        var ticket = await ReadAsync(id);

        if (ticket is null)
        {
            return false;
        }

        ticket.AssignedUserId = userId;

        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Async for updating a ticket.
    /// </summary>
    /// <param name="oldId">The identifier of the ticket to update.</param>
    /// <param name="updatedTicket">The values to apply.</param>
    /// <returns>True when the ticket was found and updated.</returns>
    public async Task<bool> UpdateAsync(int oldId, Ticket updatedTicket)
    {
        var updateTicket = await ReadAsync(oldId);

        if(updateTicket is null)
        {
            return false;
        }

        updateTicket.Title = updatedTicket.Title;
        updateTicket.Description = updatedTicket.Description;
        updateTicket.Priority = updatedTicket.Priority;
        updateTicket.AssignedUserId = updatedTicket.AssignedUserId;
        updateTicket.DueDate = updatedTicket.DueDate;
        updateTicket.Status = updatedTicket.Status;

        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Async for updating a ticket's status.
    /// </summary>
    /// <param name="id">The ticket identifier.</param>
    /// <param name="status">The new workflow status.</param>
    /// <returns>True when the ticket was found and updated.</returns>
    public async Task<bool> UpdateStatusAsync(int id, TicketStatus status)
    {
        var tStatus = await ReadAsync(id);

        if (tStatus is null)
        {
            return false;
        }

        tStatus.Status = status;

        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Async for deleting a ticket.
    /// </summary>
    /// <param name="id">The ticket identifier.</param>
    /// <returns>True when the ticket was found and deleted.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var deleteTicket = await ReadAsync(id);

        if(deleteTicket == null)
        {
            return false;
        }

        _db.Tickets.Remove(deleteTicket);
        await _db.SaveChangesAsync();
        return true;
    }
}
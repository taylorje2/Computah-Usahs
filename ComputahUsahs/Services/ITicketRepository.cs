using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;

namespace ComputahUsahs.Services;

/// <summary>
/// Interface for project ticket repo operations.
/// </summary>
public interface ITicketRepository
{
    /// <summary>
    /// Read all for viewing all tickets in a project
    /// </summary>
    /// <param name="projectId">The ID of the project the tickets are for</param>
    /// <returns>All of the tickets in a project</returns>
    Task<ICollection<Ticket>> ReadAllAsync(int projectId);

    /// <summary>
    /// Read async for a particular ticket in a project
    /// </summary>
    /// <param name="id">The ticket's ID</param>
    /// <returns>the ticket associated with the ID</returns>
    Task<Ticket?> ReadAsync(int id);

    /// <summary>
    /// Create async for creating a ticket
    /// </summary>
    /// <param name="newTicket">The new ticket being created</param>
    /// <returns>The ticket created</returns>
    Task<Ticket> CreateAsync(Ticket newTicket);

    /// <summary>
    /// Update async for updating tickets
    /// </summary>
    /// <param name="oldId">The original ID for the ticket</param>
    /// <param name="updatedTicket">The ticket being updated</param>
    /// <returns>true when the ticket has been updated</returns>
    Task<bool> UpdateAsync(int oldId, Ticket updatedTicket);

    /// <summary>
    /// Async for updating a ticket's status and Kanban/Ticket functionality
    /// </summary>
    /// <param name="id">The ticket's ID</param>
    /// <param name="status">The status of the ticket</param>
    /// <returns>True when the ticket's status has been updated</returns>
    Task<bool> UpdateStatusAsync(int id, TicketStatus status);

    /// <summary>
    /// Async for assigning a ticket to a user
    /// </summary>
    /// <param name="id">The ID of the ticket</param>
    /// <param name="userId">The ID of the user the ticket is being assigned to</param>
    /// <returns>True when a ticket is assigned to a user</returns>
    Task<bool> AssignUserAsync(int id, string? userId);

    /// <summary>
    /// Async for deleting a ticket from a project's kanban
    /// </summary>
    /// <param name="id">The id of the ticket</param>
    /// <returns>true when the ticket has been deleted</returns>
    Task<bool> DeleteAsync(int id);
}
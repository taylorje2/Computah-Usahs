using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;

namespace ComputahUsahs.Services;

public interface ITicketRepository
{
    Task<ICollection<Ticket>> ReadAllAsync(int projectId);
    Task<Ticket?> ReadAsync(int id);
    Task<Ticket> CreateAsync(Ticket newTicket);
    Task<bool> UpdateAsync(int oldId, Ticket updatedTicket);

    // Kanban/Ticket functionality
    Task<bool> UpdateStatusAsync(int id, TicketStatus status);

    Task<bool> AssignUserAsync(int id, string? userId);
    Task<bool> DeleteAsync(int id);
}
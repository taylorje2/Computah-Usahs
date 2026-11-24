using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection.Repositories;

namespace ComputahUsahs.Services;

public class TicketRepository : ITicketRepository
{
    private readonly ApplicationDbContext _db;

    public TicketRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ICollection<Ticket>> ReadAllAsync(int projectId)
    {
        
    }

    public async Task<Ticket?> ReadAsync(int id)
    {
        
    }

    public async Task<Ticket> CreateAsync(Ticket newTicket)
    {
        
    }

    public async Task<bool> UpdateAsync(int oldId, Ticket updatedTicket)
    {
        
    }

    public async Task<bool> UpdateStatusAsync(int id, TicketStatus status)
    {
        
    }

    public async Task<bool> AssignUserAsync(int id, string? userId)
    {
        
    }

    public async Task<bool> DeleteAsync(int id)
    {
        
    }
}
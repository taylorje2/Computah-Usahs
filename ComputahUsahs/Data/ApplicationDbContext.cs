using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ComputahUsahs.Models;

namespace ComputahUsahs.Data;

/// <summary>
/// Database context for the application's tables and relationships.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<User>
{
    /// <summary>
    /// Constructor for the database context.
    /// </summary>
    /// <param name="options">The context options.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
   
    /// <summary>
    /// Projects table
    /// </summary>
    public DbSet<Project> Projects => Set<Project>();

    /// <summary>
    /// Tickets table
    /// </summary>
    public DbSet<Ticket> Tickets => Set<Ticket>();

    /// <summary>
    /// Contributors table
    /// </summary>
    public DbSet<Contributor> Contributors => Set<Contributor>();

    /// <summary>
    /// Invitations table
    /// </summary>
    public DbSet<Invitation> Invitations => Set<Invitation>();

    /// <summary>
    /// Resources table
    /// </summary>
    public DbSet<Resource> Resources => Set<Resource>();

    /// <summary>
    /// Sets up the database relationships and keys.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Project -> Owner
        builder.Entity<Project>()
            .HasOne(p => p.Owner).WithMany().HasForeignKey(p => p.OwnerId).OnDelete(DeleteBehavior.Restrict);

        // Ticket -> Project
        builder.Entity<Ticket>()
            .HasOne(t => t.Project).WithMany(p => p.Tickets).HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Cascade);

        // Ticket -> AssignedUser
        builder.Entity<Ticket>()
            .HasOne(t => t.AssignedUser).WithMany().HasForeignKey(t => t.AssignedUserId).OnDelete(DeleteBehavior.SetNull);

        // Composite primary key
        builder.Entity<Contributor>()
            .HasKey(c => new { c.UserId, c.ProjectId });
        
        // Contributor -> Project
        builder.Entity<Contributor>()
            .HasOne(c => c.Project).WithMany(p => p.Contributors).HasForeignKey(c => c.ProjectId).OnDelete(DeleteBehavior.Cascade);

        // Contributor -> User
        builder.Entity<Contributor>()
            .HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Restrict);

        // Resource -> Project
        builder.Entity<Resource>()
            .HasOne(r => r.Project).WithMany(p => p.Resources).HasForeignKey(r => r.ProjectId).OnDelete(DeleteBehavior.Cascade);

        // Invitation -> Project
        builder.Entity<Invitation>()
            .HasOne(i => i.Project).WithMany(p => p.Invitations).HasForeignKey(i => i.ProjectId).OnDelete(DeleteBehavior.Cascade);

        // Invitation w/ code
        builder.Entity<Invitation>()
            .HasIndex(i => i.Code).IsUnique();
    }
}
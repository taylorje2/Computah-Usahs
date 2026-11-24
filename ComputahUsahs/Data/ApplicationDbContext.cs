using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ComputahUsahs.Models;

namespace ComputahUsahs.Data;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
   
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Contributor> Contributors => Set<Contributor>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<Resource> Resources => Set<Resource>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Project -> Owner
        builder.Entity<Project>()
            .HasOne(p => p.Owner).WithMany().HasForeignKey(p => p.OwnerId).OnDelete(DeleteBehavior.Restrict);

        // Ticket -> Project
        builder.Entity<Ticket>()
            .HasOne(t => t.Project).WithMany(p => p.Tickets).HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Cascade);

        // Tickey -> AssignedUser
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

        builder.Entity<Invitation>()
            .HasIndex(i => i.Code).IsUnique();
    }
}
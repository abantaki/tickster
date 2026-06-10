using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tickster.Core.Models;
using Tickster.Web.Models;

namespace Tickster.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasOne<ApplicationUser>()
                  .WithMany(u => u.CreatedTickets)
                  .HasForeignKey(t => t.CreatorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<ApplicationUser>()
                  .WithMany(u => u.AssignedTickets)
                  .HasForeignKey(t => t.AssignedAdminId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(t => t.Comments)
                  .WithOne(c => c.Ticket)
                  .HasForeignKey(c => c.TicketId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(t => t.Status);
            entity.HasIndex(t => t.CreatorId);
            entity.HasIndex(t => t.AssignedAdminId);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasOne<ApplicationUser>()
                  .WithMany(u => u.Comments)
                  .HasForeignKey(c => c.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

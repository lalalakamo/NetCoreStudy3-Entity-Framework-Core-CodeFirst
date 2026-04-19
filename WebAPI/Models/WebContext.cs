using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models
{
    public class WebContext : DbContext
    {
        public WebContext(DbContextOptions<WebContext> options) : base(options)
        { 
        }

        public DbSet<News> News { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<News>(entity =>
            {
                entity.Property(e => e.NewsId).HasDefaultValueSql("(newid())");
                entity.Property(e => e.Content).IsRequired();
                entity.Property(e => e.Enable).HasDefaultValue(true);
                entity.Property(e => e.EndDateTime)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.InsertDateTime)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.StartDateTime)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250);
                entity.Property(e => e.UpdateDateTime)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
            });
        }
    }
}

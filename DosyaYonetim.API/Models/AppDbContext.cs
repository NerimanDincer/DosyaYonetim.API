using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetim.API.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public DbSet<Folder> Folders { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        // YENİ EKLENEN GÖVDE GÖSTERİSİ TABLOLARI
        public DbSet<FileComment> FileComments { get; set; }
        public DbSet<FileShare> FileShares { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Folder>()
                .HasMany(f => f.SubFolders)
                .WithOne(f => f.ParentFolder)
                .HasForeignKey(f => f.ParentFolderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Folder>()
                .HasMany(f => f.Documents)
                .WithOne(d => d.Folder)
                .HasForeignKey(d => d.FolderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ActivityLog>()
                .HasOne(a => a.AppUser)
                .WithMany()
                .HasForeignKey(a => a.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<FileComment>()
                .HasOne(fc => fc.Document)
                .WithMany()
                .HasForeignKey(fc => fc.DocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<FileShare>()
                .HasOne(fs => fs.Document)
                .WithMany()
                .HasForeignKey(fs => fs.DocumentId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entityEntry in entries)
            {
                // Değiştirilme tarihini otomatik atar
                var updatedDateProp = entityEntry.Entity.GetType().GetProperty("Updated");
                if (updatedDateProp != null)
                {
                    updatedDateProp.SetValue(entityEntry.Entity, DateTime.Now);
                }

                // Sadece yeni ekleniyorsa Oluşturulma tarihini otomatik atar
                if (entityEntry.State == EntityState.Added)
                {
                    var createdDateProp = entityEntry.Entity.GetType().GetProperty("Created");
                    if (createdDateProp != null)
                    {
                        createdDateProp.SetValue(entityEntry.Entity, DateTime.Now);
                    }
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
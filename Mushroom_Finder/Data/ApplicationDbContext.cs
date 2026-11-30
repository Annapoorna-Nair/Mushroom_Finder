using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Models;

namespace Mushroom_Finder.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public DbSet<MushroomEntity> Mushrooms => Set<MushroomEntity>();

        public DbSet<ForumPost> ForumPosts => Set<ForumPost>();

        public DbSet<ForumComment> ForumComments => Set<ForumComment>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ForumPost>()
                .HasOne(post => post.Author)
                .WithMany()
                .HasForeignKey(post => post.AuthorId)
                .IsRequired();

            modelBuilder.Entity<ForumComment>()
                .Property(comment => comment.Body)
                .HasMaxLength(1000);

            modelBuilder.Entity<ForumComment>()
                .HasOne(comment => comment.ForumPost)
                .WithMany(post => post.Comments)
                .HasForeignKey(comment => comment.ForumPostId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            modelBuilder.Entity<ForumComment>()
                .HasOne(comment => comment.Author)
                .WithMany()
                .HasForeignKey(comment => comment.AuthorId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
        }
    }
}

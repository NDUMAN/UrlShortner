using Microsoft.EntityFrameworkCore;
using UrlShortner.Entities;
using UrlShortner.Services;


namespace UrlShortner
{
    public class ApplicationDBContext : DbContext
    {

        public ApplicationDBContext(DbContextOptions options) : base(options) 
        {
        
        
        }


        public DbSet<ShortenedUrl> ShortenedUrls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShortenedUrl>(builder =>
            {

                builder.Property(s => s.Code).HasMaxLength(UrlShorteningService.NumberOfCharsInShortLink);

                builder.HasIndex(s => s.Code).IsUnique();


            });

        }

    }
}

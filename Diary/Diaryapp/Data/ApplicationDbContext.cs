using Diaryapp.Models;
using Microsoft.EntityFrameworkCore;

namespace Diaryapp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


        public DbSet<Diary> Diaries{ get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Diary>().HasData(
                new Diary
                {
                Id = 1,
                Title = "go shopping",
                Content = "shopping with my sister",
                CreatedAt = new DateTime(2025,1,6)},
                new Diary 
                {
                Id = 2,
                Title = "go hiking", 
                Content = "hiking with my sister", 
                CreatedAt = new DateTime(2025,1,3) },
                new Diary 
                {
                Id = 3, 
                Title = "studing", 
                Content = "studing for exam",
                CreatedAt = new DateTime(2025,1,4) });
        }
    }
}

using MentorAppLab.Models;
using Microsoft.EntityFrameworkCore;

namespace MentorAppLab.Data
{
    public class MentorAppDbContext : DbContext
    {
        public DbSet<Slider> Sliders { get; set; }
        public MentorAppDbContext(DbContextOptions<MentorAppDbContext> options) : base(options)
        {
        }
    }
}

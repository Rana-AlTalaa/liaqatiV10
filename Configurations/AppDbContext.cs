using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using مشروع_للبلدية.Models;

namespace مشروع_للبلدية.Configurations
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }



        public DbSet<Citizent> Citizent { get; set; }

    



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
        }




    }
}

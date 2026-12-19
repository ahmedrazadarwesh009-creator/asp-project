using Microsoft.EntityFrameworkCore;
using my_web_app.Models;

namespace my_web_app.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        
        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products {  get; set; }



    }
}

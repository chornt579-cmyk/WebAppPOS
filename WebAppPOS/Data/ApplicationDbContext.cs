using Microsoft.EntityFrameworkCore;
using WebAppPOS.Models;

namespace WebAppPOS.Data
{
    public class ApplicationDbContext​​​​​​​ : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {

        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=TEANCHORN\\SQLEXPRESS;Database=pos;User Id=sa;Password=1234567890;TrustServerCertificate=True;");
        //    base.OnConfiguring(optionsBuilder);
        //}
        //dotnet ef migration add initialCreate 
        //dotnet ef database update

        //Add-Migration initialCreate
        //Update-Datebase
        public DbSet<Category> Categories { get; set; }

    }
}

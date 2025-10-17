using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> option) : base(option)
        {

        }

        // Initializando o Product no banco de dados
        public DbSet<Product> ContextProduct { get; set; }
    }
}

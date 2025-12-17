using Microsoft.EntityFrameworkCore;
using StoreProject.Models;

namespace StoreProject.Context
{
    public class StoreContext: DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options)
        {

        }


        public DbSet<Product> Product { get; set; }
    }

    
}

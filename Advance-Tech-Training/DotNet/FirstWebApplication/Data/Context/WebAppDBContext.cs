using FirstWebApplication.Data.Entities.Base;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApplication.Data.Context
{
    public class WebAppDBContext : DbContext
    {
        public WebAppDBContext(DbContextOptions<WebAppDBContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}

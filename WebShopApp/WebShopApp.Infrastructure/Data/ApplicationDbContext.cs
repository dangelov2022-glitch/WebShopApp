using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using WebShopApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace WebShopApp.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }
        }
    }


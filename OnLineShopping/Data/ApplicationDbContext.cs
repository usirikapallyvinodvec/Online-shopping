using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnLineShopping.Models;

namespace OnLineShopping.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SpecialTag> SpecialTags { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; } 
        public DbSet<OnLineShopping.Models.RegisterViewModel> RegisterViewModel { get; set; } = default!;
        public DbSet<OnLineShopping.Models.LoginViewModel> LoginViewModel { get; set; } = default!;
        public DbSet<OnLineShopping.Models.RoleViewModel> RoleViewModel { get; set; } = default!;
        public DbSet<OnLineShopping.Models.EditRoleViewModel> EditRoleViewModel { get; set; } = default!;
        public DbSet<OnLineShopping.Models.UserRoleViewModel> UserRoleViewModel { get; set; } = default!;


    }
}

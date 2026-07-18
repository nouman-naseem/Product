using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Data;

public static class ModelBuilderExtension
{
    public static void Seed(this ModelBuilder modelBuilder)
    {

        var roleId = new Guid("A3314BE5-4C77-4FB6-82AD-302014682A73");

        var adminId = new Guid("69DB714F-9576-45BA-B5B7-F00649BE01DE");

        modelBuilder.Entity<RoleIdentity>().HasData(new RoleIdentity
        {
            Id = roleId,
            Name = Role.Admin.ToString(),
            NormalizedName = Role.Admin.ToString(),
        });
        modelBuilder.Entity<RoleIdentity>().HasData(new RoleIdentity
        {
            Id = new Guid("B4314BE5-4C77-4FB6-82AD-302014682B13"),
            Name = Role.User.ToString(),
            NormalizedName = Role.User.ToString(),
        });

        var hashed = new PasswordHasher<ApplicationUser>();
        modelBuilder.Entity<ApplicationUser>().HasData(new ApplicationUser
        {
            Id = adminId,
            UserName = "admin",
            NormalizedUserName = "admin",
            Email = "admin@gmail.com",
            NormalizedEmail = "ADMIN@GMAIL.COM",
            EmailConfirmed = true,
            PasswordHash = hashed.HashPassword(null, "P@ssw0rd"),
            SecurityStamp = string.Empty,
            Name = "Admin 1",
        });

        modelBuilder.Entity<UserRoles>().HasData(new UserRoles
        {
            RoleId = roleId,
            UserId = adminId
        });
        modelBuilder.Entity<Product>().HasData(
    new Product
    {
        Id = 1,
        Name = "Apple iPhone 16",
        Price = 999.99m,
        Colour = "Black",
        CreatedDate = new DateTime(2026, 1, 1),
        UpdatedDate = null
    },
    new Product
    {
        Id = 2,
        Name = "Samsung Galaxy S25",
        Price = 899.99m,
        Colour = "Blue",
        CreatedDate = new DateTime(2026, 1, 1),
        UpdatedDate = null
    },
    new Product
    {
        Id = 3,
        Name = "Google Pixel 10",
        Price = 799.99m,
        Colour = "White",
        CreatedDate = new DateTime(2026, 1, 1),
        UpdatedDate = null
    },
    new Product
    {
        Id = 4,
        Name = "OnePlus 14",
        Price = 749.99m,
        Colour = "Black",
        CreatedDate = new DateTime(2026, 1, 1),
        UpdatedDate = null
    },
    new Product
    {
        Id = 5,
        Name = "Xiaomi 16 Pro",
        Price = 699.99m,
        Colour = "Red",
        CreatedDate = new DateTime(2026, 1, 1),
        UpdatedDate = null
    }
);
    }
}

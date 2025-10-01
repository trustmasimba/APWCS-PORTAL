using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Portal.Areas.Identity.Data;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Data
{
    public class AuthDbContext : IdentityDbContext<ApplicationUser>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options)
            : base(options)
        {

        }

        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);
        //    // Customize the ASP.NET Identity model and override the defaults if needed.
        //    // For example, you can rename the ASP.NET Identity table names and more.
        //    // Add your customizations after calling base.OnModelCreating(builder);
        //}

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<ApplicationUser>().ToTable("User").Property(p => p.Id).HasColumnName("UserId");
        //    modelBuilder.Entity<IdentityUserRole<int>>().ToTable("UserRole").HasKey(t => new { t.UserId, t.RoleId });
        //    modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("UserLogin").HasKey(p => new { p.LoginProvider, p.ProviderKey });
        //    modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaim");
        //    modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("UserClaim").Property(p => p.Id).HasColumnName("UserClaimId");
        //    modelBuilder.Entity<IdentityRole<int>>().ToTable("Role").Property(p => p.Id).HasColumnName("RoleId");
        //    modelBuilder.Entity<IdentityUserToken<int>>().ToTable("UserToken").HasKey(t => new { t.UserId, t.LoginProvider, t.Name }); ;
        //}

        public DbSet<ActivityLog> ActivityLog { get; set; }

        

    }
}

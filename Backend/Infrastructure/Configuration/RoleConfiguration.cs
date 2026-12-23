using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
    internal class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = "a0000000-0000-4000-8000-000000000001",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "a1b2c3d4-0000-0000-0000-000000000001"
                },
                new IdentityRole
                {
                    Id = "a0000000-0000-4000-8000-000000000002",
                    Name = "Owner",
                    NormalizedName = "OWNER",
                    ConcurrencyStamp = "a1b2c3d4-0000-0000-0000-000000000002"
                },
                new IdentityRole
                {
                    Id = "a0000000-0000-4000-8000-000000000003",
                    Name = "Player",
                    NormalizedName = "PLAYER",
                    ConcurrencyStamp = "a1b2c3d4-0000-0000-0000-000000000003"
                }
            );
        }
    }
}

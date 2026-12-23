using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Infrastructure.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Role).HasDefaultValue("Player");
            builder.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Role).HasMaxLength(20).IsRequired();
            builder.Property(x => x.PhoneNumber).HasColumnName("Phone")
               .HasMaxLength(15);
            /*
              columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "Phone", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "a0000000-0000-4000-8000-000000000001", 0, "b9b61dfc-1d9c-4892-b0a3-4b30cacba22f", "owner2@sportsx.local", false, "Owner", "User 2", false, null, null, null, "AQAAAAEAACcQAAAAEOwnerSeedHash2", "0102000002", false, "Owner", "535d588e-46cc-4b2d-be43-49ad81208a04", false, null },
                    { "a0000000-0000-4000-8000-000000000002", 0, "87ef49eb-f9c5-491b-a18f-2e2735393316", "owner1@sportsx.local", false, "Owner", "User 1", false, null, null, null, "AQAAAAEAACcQAAAAEOwnerSeedHash1", "0102000001", false, "Owner", "c5866676-d1be-4115-9516-0f6a1d5a4582", false, null },
                    { "a0000000-0000-4000-8000-000000000004", 0, "7e8a142e-f0c4-4f3a-9f9a-1003b9fe9f1b", "admin1@sportsx.local", false, "Admin", "User 1", false, null, null, null, "AQAAAAEAACcQAAAAEAdminSeedHash1", "0101000001", false, "Admin", "b7ea2196-b7d8-4fa7-96c6-2f71bbe80348", false, null },
                    { "b0000000-0000-4000-8000-000000000001", 0, "77d8c44c-a704-4018-821d-43753e318d36", "player1@sportsx.local", false, "Player User 1", "Player User 1", false, null, null, null, "AQAAAAEAACcQAAAAEPlayerSeedHash1", "0103000001", false, "Player", "ae691424-69e7-4fab-93a0-6d8318f56ab6", false, null },
                    { "b0000000-0000-4000-8000-000000000002", 0, "aac14a0d-5ad5-4cdf-93d3-e8b5442745e9", "player2@sportsx.local", false, "Player User 2", "Player User 2", false, null, null, null, "AQAAAAEAACcQAAAAEPlayerSeedHash1", "0103000001", false, "Player", "76e90434-3467-47e8-9a7d-21f41a1a1f34", false, null }
                });
             */
            builder.HasData(
            new User
            {
                Id = "a0000000-0000-4000-8000-000000000004",
                FirstName = "Admin",
                LastName = "User 1",
                Email = "admin1@sportsx.local",
                PasswordHash = "AQAAAAEAACcQAAAAEAdminSeedHash1",
                PhoneNumber = "0101000001",
                Role = "Admin",
                AccessFailedCount = 0,
                ConcurrencyStamp = "b9b61dfc-1d9c-4892-b0a3-4b30cacba22f",
                SecurityStamp = "b7ea2196-b7d8-4fa7-96c6-2f71bbe80348",

            },
            new User
            {
                Id = "a0000000-0000-4000-8000-000000000002",
                FirstName = "Owner",
                LastName = "User 1",
                Email = "owner1@sportsx.local",
                PasswordHash = "AQAAAAEAACcQAAAAEOwnerSeedHash1",
                PhoneNumber = "0102000001",
                Role = "Owner",
                AccessFailedCount = 0,
                ConcurrencyStamp = "87ef49eb-f9c5-491b-a18f-2e2735393316",
                SecurityStamp = "c5866676-d1be-4115-9516-0f6a1d5a4582",

            },
            new User
            {
                Id = "a0000000-0000-4000-8000-000000000001",
                FirstName = "Owner",
                LastName = "User 2",
                Email = "owner2@sportsx.local",
                PasswordHash = "AQAAAAEAACcQAAAAEOwnerSeedHash2",
                PhoneNumber = "0102000002",
                Role = "Owner",
                AccessFailedCount = 0,
                ConcurrencyStamp = "b9b61dfc-1d9c-4892-b0a3-4b30cacba22f",
                SecurityStamp = "535d588e-46cc-4b2d-be43-49ad81208a04",

            },

            new User
            {
                Id = "b0000000-0000-4000-8000-000000000001",
                FirstName = "Player User 1",
                LastName = "Player User 1",
                Email = "player1@sportsx.local",
                PasswordHash = "AQAAAAEAACcQAAAAEPlayerSeedHash1",
                PhoneNumber = "0103000001",
                Role = "Player",
                AccessFailedCount = 0,
                ConcurrencyStamp = "77d8c44c-a704-4018-821d-43753e318d36",
                SecurityStamp = "ae691424-69e7-4fab-93a0-6d8318f56ab6",

            },
            new User
            {
                Id = "b0000000-0000-4000-8000-000000000002",
                AccessFailedCount=0,
                FirstName = "Player User 2",
                LastName = "Player User 2",
                Email = "player2@sportsx.local",
                PasswordHash = "AQAAAAEAACcQAAAAEPlayerSeedHash1",
                PhoneNumber = "0103000001",
                Role = "Player",
                ConcurrencyStamp = "aac14a0d-5ad5-4cdf-93d3-e8b5442745e9",
                SecurityStamp = "76e90434-3467-47e8-9a7d-21f41a1a1f34",

            }

            );
        }
    }
}

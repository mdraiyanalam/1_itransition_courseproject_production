using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using talentacquisition_jobplacement.Models;

namespace talentacquisition_jobplacement.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AttributeDefinition> AttributeDefinitions { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<PositionAttribute> PositionAttributes { get; set; }
        public DbSet<CV> CVs { get; set; }
        public DbSet<CVValue> CVValues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // PositionAttribute
            modelBuilder.Entity<PositionAttribute>()
                .HasOne("Position")
                .WithMany("Attributes")
                .HasForeignKey("PositionId")
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PositionAttribute>()
                .HasOne("Attribute")
                .WithMany()
                .HasForeignKey("AttributeDefinitionId");

            // CV
            modelBuilder.Entity<CV>()
                .HasOne("Position")
                .WithMany()
                .HasForeignKey("PositionId");

            // CVValue
            modelBuilder.Entity<CVValue>()
                .HasOne("CV")
                .WithMany("Values")
                .HasForeignKey("CVId")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
using ContactDoctor.Models;
using Microsoft.EntityFrameworkCore;
using DoctorAppointment.Models;

namespace P02_SalesDatabase.Data
{
    public class SalesContext : DbContext
    {
        public DbSet<Doctor> Products { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog= DoctorAppointment;User ID=sa;Password=xxxx;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // Doctor
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Specialization).IsRequired().HasMaxLength(50);
                entity.Property(e=>e.Img).HasMaxLength(250);
            });

           
        }
    }
}

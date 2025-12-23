using Microsoft.EntityFrameworkCore;

namespace _8_Sample_Model_Binding_Validation.Models
{
	public class TravelAgencyDbContext : DbContext
	{
		public DbSet<Passenger> Passengers { get; set; }
		public DbSet<Ticket> Tickets { get; set; }

		public TravelAgencyDbContext(DbContextOptions<TravelAgencyDbContext> options)
			: base(options)
		{
		}

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TravelAgencyDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Passenger>()
				.HasMany(p => p.Addresses)
				.WithOne()
				.HasForeignKey(f => f.PassengerId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Passenger>()
				.HasMany(a => a.Tickets)
				.WithOne()
				.HasForeignKey(t => t.PassengerId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Trip>()
				.HasMany(t => t.Tickets)
				.WithOne(a => a.Trip)
				.HasForeignKey(f => f.TripId) 
				.OnDelete(DeleteBehavior.Cascade);
		}
	}
}

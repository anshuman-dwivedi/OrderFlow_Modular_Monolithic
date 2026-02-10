using Microsoft.EntityFrameworkCore;
using OrderFlow.Modules.Orders.Domain;
using OrderFlow.Modules.Orders.Domain.Repositories;
using OrderFlow.Modules.Orders.Infrastructure.Persistence;

namespace OrderFlow.Modules.Orders.Infrastructure.Persistence;

public class OrdersDbContext : DbContext
{
	public OrdersDbContext(DbContextOptions<OrdersDbContext> options)
		: base(options)
	{
	}

	public DbSet<Order> Orders => Set<Order>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Order>(builder =>
		{
			builder.HasKey(o => o.Id);

			builder.Property(o => o.Amount)
				   .HasPrecision(18, 2);

			builder.Property(o => o.Status)
				   .IsRequired();

			builder.Property(o => o.CreatedAt)
				   .IsRequired();
		});
	}

}


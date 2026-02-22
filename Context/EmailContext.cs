using EmailNightProject.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmailNightProject.Context
{
	public class EmailContext:IdentityDbContext<AppUser>
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=.;Initial Catalog=EmailNightDb;Integrated Security=true;TrustServerCertificate=true");
		}

        public DbSet<Message> Messages { get; set; }
		public DbSet<Category> Categories { get; set; }


	}
}

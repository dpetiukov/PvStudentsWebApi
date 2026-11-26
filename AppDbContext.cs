using Microsoft.EntityFrameworkCore;

namespace PvStudentsWebApi;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Owner> Owners { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // optionsBuilder.UseSqlite("Data source=students.db");
        optionsBuilder.UseNpgsql("Host=db;Port=5432;Username=postgres;Password=mysecretpassword;Database=postgres");

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seeding
        modelBuilder.Entity<Student>(e =>
        {
            e.HasData(
                new Student { Id = 1, Name = "Nikita", Age = 24 },
                new Student { Id = 2, Name = "Oleg", Age = 42 },
                new Student { Id = 3, Name = "Anna", Age = 20 },
                new Student { Id = 4, Name = "Maria", Age = 22 },
                new Student { Id = 5, Name = "Dmytro", Age = 19 },
                new Student { Id = 6, Name = "Olena", Age = 31 },
                new Student { Id = 7, Name = "Andrii", Age = 27 },
                new Student { Id = 8, Name = "Sofia", Age = 21 },
                new Student { Id = 9, Name = "Taras", Age = 35 },
                new Student { Id = 10, Name = "Iryna", Age = 28 }       
            );
        });
        modelBuilder.Entity<Car>(e =>
        {
            e.HasData(
                new Car { Id = 1, Name = "Nikita", Model = "24" },
                new Car { Id = 2, Name = "Oleg", Model = "42" },
                new Car { Id = 3, Name = "Anna", Model = "20" },
                new Car { Id = 4, Name = "Maria", Model = "22" },
                new Car { Id = 5, Name = "Dmytro", Model = "19" },
                new Car { Id = 6, Name = "Olena", Model = "31" },
                new Car { Id = 7, Name = "Andrii", Model = "27" },
                new Car { Id = 8, Name = "Sofia", Model = "21" },
                new Car { Id = 9, Name = "Taras", Model = "35" },
                new Car { Id = 10, Name = "Iryna", Model = "28" }
            );
        });
        modelBuilder.Entity<Owner>(e =>
        {
            e.HasData(
                new Owner { Id = 1, Name = "Nikita" },
                new Owner { Id = 2, Name = "Oleg" },
                new Owner { Id = 3, Name = "Anna" },
                new Owner { Id = 4, Name = "Maria" },
                new Owner { Id = 5, Name = "Dmytro" },
                new Owner { Id = 6, Name = "Olena" },
                new Owner { Id = 7, Name = "Andrii" },
                new Owner { Id = 8, Name = "Sofia" },
                new Owner { Id = 9, Name = "Taras" },
                new Owner { Id = 10, Name = "Iryna" }
            );
        });
    }
}

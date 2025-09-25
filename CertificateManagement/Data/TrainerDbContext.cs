using Microsoft.EntityFrameworkCore;
using TrainingManagement.Models;

namespace TrainingManagement.Data
{
    public class TrainerDbContext : DbContext
    {
        public TrainerDbContext(DbContextOptions<TrainerDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Districts> Districts { get; set; }
        public DbSet<Circuits> Circuits { get; set; }
        public DbSet<Schools> Schools { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Sessions> Sessions { get; set; }
        public DbSet<SessionCourses> SessionCourses { get; set; }
        public DbSet<Attendees> Attendees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map tables
            modelBuilder.Entity<Districts>().ToTable("Districts");
            modelBuilder.Entity<Circuits>().ToTable("Circuits");
            modelBuilder.Entity<Schools>().ToTable("Schools");
            modelBuilder.Entity<Courses>().ToTable("Courses");
            modelBuilder.Entity<Sessions>().ToTable("Sessions");
            modelBuilder.Entity<SessionCourses>().ToTable("SessionCourses");
            modelBuilder.Entity<Attendees>().ToTable("Attendees");

            // Keys
            modelBuilder.Entity<Districts>().HasKey(d => d.DistrictsID);
            modelBuilder.Entity<Circuits>().HasKey(c => c.CircuitsID);
            modelBuilder.Entity<Schools>().HasKey(s => s.SchoolsID);
            modelBuilder.Entity<Courses>().HasKey(c => c.CoursesID);
            modelBuilder.Entity<Sessions>().HasKey(s => s.SessionsID);
            modelBuilder.Entity<SessionCourses>().HasKey(sc => sc.SessionCourseID);
            modelBuilder.Entity<Attendees>().HasKey(a => a.AttendeesID);

            // Relationships
            modelBuilder.Entity<Circuits>()
                .HasOne(c => c.Districts)
                .WithMany(d => d.Circuits)
                .HasForeignKey(c => c.DistrictsID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Schools>()
                .HasOne(s => s.Circuits)
                .WithMany(c => c.Schools)
                .HasForeignKey(s => s.CircuitsID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SessionCourses>()
                .HasOne(sc => sc.Sessions)
                .WithMany(s => s.SessionCourses)
                .HasForeignKey(sc => sc.SessionsID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SessionCourses>()
                .HasOne(sc => sc.Courses)
                .WithMany(c => c.SessionCourses)
                .HasForeignKey(sc => sc.CoursesID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendees>()
                .HasOne(a => a.Sessions)
                .WithMany(s => s.Attendees)
                .HasForeignKey(a => a.SessionsID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attendees>()
                .HasOne(a => a.Courses)
                .WithMany(c => c.Attendees) // ✅ Make sure Courses model has ICollection<Attendees>
                .HasForeignKey(a => a.CoursesID)
                .OnDelete(DeleteBehavior.Restrict);

            // Computed column
            modelBuilder.Entity<Attendees>()
                .Property(a => a.EmailAddress)
                .HasComputedColumnSql("[PersalNumber] + '@ecschools.org.za'", stored: true);

            // Unique constraints
            modelBuilder.Entity<Attendees>()
                .HasIndex(a => a.PersalNumber)
                .IsUnique();
        }
    }
}

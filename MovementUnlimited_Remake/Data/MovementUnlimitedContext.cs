using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Models;

namespace MovementUnlimited_Remake.Data
{
    public class MovementUnlimitedContext : DbContext
    {
        public MovementUnlimitedContext(DbContextOptions<MovementUnlimitedContext> options)
                : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<SessionExercise> SessionExercises { get; set; }
        public DbSet<SessionType> SessionTypes { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<SessionSOAP> SessionSOAPs { get; set; }
        public DbSet<Apparatus> Apparatuses { get; set; }
<<<<<<< Updated upstream
        public DbSet<Prop> Props { get; set; }

=======
         
>>>>>>> Stashed changes
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //DEPARTMENT
            //Department to Staff
            modelBuilder.Entity<Department>()
                 .HasMany<Staff>(d => d.Staffs)
                 .WithOne(s => s.Department)
                 .HasForeignKey(s => s.DepartmentID)
                 .OnDelete(DeleteBehavior.Restrict);

            //Session to session type
            modelBuilder.Entity<SessionType>()
                .HasMany<Session>(st => st.Sessions)
                .WithOne(s => s.SessionType)
                .HasForeignKey(s => s.SessionTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            //STAFF
            //Staff to sessions
            modelBuilder.Entity<Staff>()
                 .HasMany<Session>(d => d.Sessions)
                 .WithOne(p => p.Staff)
                 .HasForeignKey(p => p.StaffID)
                 .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Session>()
                .HasKey(s => s.ID); 

            //CLIENT
            //Client to sessions
            modelBuilder.Entity<Client>()
                 .HasMany<Session>(d => d.Sessions)
                 .WithOne(p => p.Client)
                 .HasForeignKey(p => p.ClientID)
                 .OnDelete(DeleteBehavior.Restrict);

            //SOAP
            //Session to session SOAP
            modelBuilder.Entity<Session>()
                .HasOne(s => s.SessionSOAP)
                .WithOne(soap => soap.Session)
                .HasForeignKey<SessionSOAP>(s => s.SessionID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Session>()
                .HasMany(s => s.SessionExercises)
                .WithOne(e => e.Session)
                .HasForeignKey(e => e.SessionID)
                .OnDelete(DeleteBehavior.Cascade);

            //Apparatus to Session Exercise
            modelBuilder.Entity<Apparatus>()
                .HasMany(e => e.SessionExercises)
                .WithOne(a => a.Apparatus)
                .HasForeignKey(e => e.ApparatusID)
                .OnDelete(DeleteBehavior.Restrict);

<<<<<<< Updated upstream
            //Prop to Session Exercise
            modelBuilder.Entity<Prop>()
                .HasMany(e => e.SessionExercises)
                .WithOne(p => p.Prop)
                .HasForeignKey(e => e.PropID)
                .OnDelete(DeleteBehavior.Restrict);
=======
            modelBuilder.Entity<Session>()
                .HasMany(s => s.SessionExercises)
                .WithOne(e => e.Session)
                .HasForeignKey(e => e.SessionID)
                .OnDelete(DeleteBehavior.Cascade);
            ////session to session exercise
            //modelBuilder.Entity<Session>()
            //    .HasMany(s => s.SessionExercises)
            //    .WithOne(se => se.Session)
            //    .HasForeignKey(se => se.SessionID)
            //    .OnDelete(DeleteBehavior.Cascade);
>>>>>>> Stashed changes

            //modelBuilder.Entity<SessionExercise>()
            //    .HasOne(e => e.Apparatus)
            //    .WithOne(a => a.SessionExercise)
            //    .HasForeignKey<Apparatus>(e => e.SessionExerciseID)
            //    .OnDelete(DeleteBehavior.Restrict);

            //Session Exercise to Apparatus
            //modelBuilder.Entity<SessionExercise>()
            //    .HasOne(e => e.Prop)
            //    .WithOne(p => p.SessionExercise)
            //    .HasForeignKey<Prop>(e => e.SessionExerciseID)
            //    .OnDelete(DeleteBehavior.Restrict);

        }
    }
}

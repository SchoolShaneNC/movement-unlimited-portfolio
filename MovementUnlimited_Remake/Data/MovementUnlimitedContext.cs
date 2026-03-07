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
            //Session SOAP to session
            modelBuilder.Entity<SessionSOAP>()
                .HasMany<Session>(soap => soap.Sessions)
                .WithOne(s => s.SessionSOAP)
                .HasForeignKey(s => s.SessionSOAPID)
                .OnDelete(DeleteBehavior.Restrict);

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

            ////session exercise to apparatus
            //modelBuilder.Entity<SessionExercise>()
            //    .HasMany(s => s.Apparatuses)
            //    .WithOne(se => se.SessionExercise)
            //    .HasForeignKey(se => se.SessionExerciseID)
            //    .OnDelete(DeleteBehavior.Restrict);

            ////Session to client
            //modelBuilder.Entity<Session>()
            //    .HasOne(s => s.Client)
            //    .WithMany(c => c.Sessions)
            //    .HasForeignKey(s => s.ClientID)
            //    .OnDelete(DeleteBehavior.Restrict);

            //One to one relationships for session
            //Session to session physio status
            //modelBuilder.Entity<Session>()
            //    .HasOne(s => s.SessionPhysioStatus)
            //    .WithOne(ps => ps.Session)
            //    .HasForeignKey<SessionPhysioStatus>(ps => ps.SessionID)
            //    .OnDelete(DeleteBehavior.Cascade);
            ////Session to session SOAP
            //modelBuilder.Entity<Session>()
            //    .HasOne(s => s.SessionSOAP)
            //    .WithOne(soap => soap.Session)
            //    .HasForeignKey<SessionSOAP>(soap => soap.SessionID)
            //    .OnDelete(DeleteBehavior.Cascade);
            ////Session to session equip setting
            //modelBuilder.Entity<Session>()
            //    .HasOne(s => s.SessionEquipSetting)
            //    .WithOne(es => es.Session)
            //    .HasForeignKey<SessionEquipSetting>(es => es.SessionID)
            //    .OnDelete(DeleteBehavior.Cascade);
            ////Session to session admin
            //modelBuilder.Entity<Session>()
            //    .HasOne(s => s.SessionAdmin)
            //    .WithOne(sa => sa.Session)
            //    .HasForeignKey<SessionAdmin>(sa => sa.SessionID)
            //    .OnDelete(DeleteBehavior.Cascade);

            //SESSION
            //Session to session exercises
            //modelBuilder.Entity<Session>()
            //    .HasMany(s => s.SessionExercises)
            //    .WithOne(se => se.Session)
            //    .HasForeignKey(se => se.SessionID)
            //    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

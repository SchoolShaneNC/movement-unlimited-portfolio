using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Models;

namespace MovementUnlimited_Remake.Data
{
    public class MovementUnlimitedContext : DbContext
    {
        //To give access to IHttpContextAccessor for Audit Data with IAuditable
        private readonly IHttpContextAccessor _httpContextAccessor;
        //Property to hold the UserName value
        public string UserName
        {
            get; private set;
        }
        public MovementUnlimitedContext(DbContextOptions<MovementUnlimitedContext> options, IHttpContextAccessor httpContextAccessor)
        : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
            if (_httpContextAccessor.HttpContext != null)
            {
                //We have a HttpContext, but there might not be anyone Authenticated
                UserName = _httpContextAccessor.HttpContext?.User.Identity.Name;
                UserName ??= "Unknown";
            }
            else
            {
                //No HttpContext so seeding data
                UserName = "Seed Data";
            }
        }
        public MovementUnlimitedContext(DbContextOptions<MovementUnlimitedContext> options)
            : base(options)
        {
            _httpContextAccessor = null!;
            UserName = "Seed Data";
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<SessionExercise> SessionExercises { get; set; }
        public DbSet<SessionType> SessionTypes { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<SessionSOAP> SessionSOAPs { get; set; }
        public DbSet<Apparatus> Apparatuses { get; set; }
        public DbSet<Prop> Props { get; set; }

        public DbSet<Help> Helps { get; set; }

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

            //Prop to Session Exercise
            modelBuilder.Entity<Prop>()
                .HasMany(e => e.SessionExercises)
                .WithOne(p => p.Prop)
                .HasForeignKey(e => e.PropID)
                .OnDelete(DeleteBehavior.Restrict);
            //Unique PIN
            modelBuilder.Entity<Staff>()
                .HasIndex(s => s.PIN)
                .IsUnique();
        }


        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            OnBeforeSaving();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default(CancellationToken))
        {
            OnBeforeSaving();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void OnBeforeSaving()
        {
            var entries = ChangeTracker.Entries();
            foreach (var entry in entries)
            {
                if (entry.Entity is IAuditable trackable)
                {
                    var now = DateTime.UtcNow;
                    switch (entry.State)
                    {
                        case EntityState.Modified:
                            trackable.UpdatedOn = now;
                            trackable.UpdatedBy = UserName;
                            break;

                        case EntityState.Added:
                            trackable.CreatedOn = now;
                            trackable.CreatedBy = UserName;
                            trackable.UpdatedOn = now;
                            trackable.UpdatedBy = UserName;
                            break;
                    }
                }
            }
        }


    }
}

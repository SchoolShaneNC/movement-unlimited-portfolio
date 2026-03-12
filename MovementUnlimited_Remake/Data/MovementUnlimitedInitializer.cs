using Humanizer.Localisation;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Models;
using System.Diagnostics;

namespace MovementUnlimited_Remake.Data
{
    public class MovementUnlimitedInitializer
    {
        /// <summary>
        /// Prepares the Database and seeds data as required
        /// </summary>
        /// <param name="serviceProvider">DI Container</param>
        /// <param name="DeleteDatabase">Delete the database and start from scratch</param>
        /// <param name="UseMigrations">Use Migrations or EnsureCreated</param>
        /// <param name="SeedSampleData">Add optional sample data</param>
        public static void Initialize(IServiceProvider serviceProvider,
            bool DeleteDatabase = true, bool UseMigrations = true, bool SeedSampleData = true)
        {
            using (var context = new MovementUnlimitedContext(
                serviceProvider.GetRequiredService<DbContextOptions<MovementUnlimitedContext>>()))
            {
                //DeleteDatabase = true;
                //Refresh the database as per the parameter options
                #region Prepare the Database

                try
                {
                    //Note: .CanConnect() will return false if the database is not there!
                    if (DeleteDatabase || !context.Database.CanConnect())
                    {
                        context.Database.EnsureDeleted(); //Delete the existing version 
                        if (UseMigrations)
                        {
                            context.Database.Migrate(); //Create the Database and apply all migrations
                        }
                        else
                        {
                            context.Database.EnsureCreated(); //Create and update the database as per the Model
                        }
                        //Here is a good place to create any additional database objects such as Triggers or Views
                        //----------------------------------------------------------------------------------------
                    }
                    else //The database is already created
                    {
                        if (UseMigrations)
                        {
                            context.Database.Migrate(); //Apply all migrations
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.GetBaseException().Message);
                }
                #endregion

                //Seed required Data
                #region Seed Required Data
                try
                {
                    if (!context.Departments.Any())
                    {
                        context.Departments.AddRange(
                            new Department { Name = "Teacher" },
                            new Department { Name = "Physiotherapist" },
                            new Department { Name = "Admin" }
                            );
                        context.SaveChanges();
                    }
                    if (!context.Staffs.Any())
                    {
                        context.Staffs.AddRange(
                           new Staff { FirstName = "Allison", LastName = "Kares", DepartmentID = 1 },
                           new Staff { FirstName = "Keith", LastName = "Pale", DepartmentID = 3 },
                           new Staff { FirstName = "Victoria", LastName = "Ramoso", DepartmentID = 2 },
                           new Staff { FirstName = "Morshy", LastName = "Laganas", DepartmentID = 3 },
                           new Staff { FirstName = "Shane", LastName = "Milton", DepartmentID = 2 },
                           new Staff { FirstName = "William", LastName = "Anwar", DepartmentID = 1 },
                           new Staff { FirstName = "Ghassan", LastName = "Abulaila", DepartmentID = 2 },
                           new Staff { FirstName = "Brayden", LastName = "Kallaumbah", DepartmentID = 1 }
                           );
                        context.SaveChanges();
                    }
                    if (!context.Clients.Any())
                    {
                        context.Clients.AddRange(
                            new Client { FirstName = "Todd", LastName = "Smith", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-40)) },
                            new Client { FirstName = "Linda", LastName = "Johnson", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-20)) },
                            new Client { FirstName = "Michael", LastName = "Brown", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-42)) },
                            new Client { FirstName = "Sarah", LastName = "Davis", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-31)) },
                            new Client { FirstName = "James", LastName = "Wilson", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-40)) },
                            new Client { FirstName = "Emily", LastName = "Taylor", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-32)) },
                            new Client { FirstName = "Robert", LastName = "Anderson", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-31)) },
                            new Client { FirstName = "Jessica", LastName = "Thomas", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-41)) },
                            new Client { FirstName = "William", LastName = "Moore", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-52)) },
                            new Client { FirstName = "Ashley", LastName = "Martin", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-20)) },
                            new Client { FirstName = "David", LastName = "Jackson", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-20)) },
                            new Client { FirstName = "Amanda", LastName = "White", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-24)) },
                            new Client { FirstName = "Richard", LastName = "Harris", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-41)) },
                            new Client { FirstName = "Megan", LastName = "Clark", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-45)) },
                            new Client { FirstName = "Joseph", LastName = "Lewis", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-41)) },
                            new Client { FirstName = "Nicole", LastName = "Robinson", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-41)) },
                            new Client { FirstName = "Charles", LastName = "Walker", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-31)) },
                            new Client { FirstName = "Brittany", LastName = "Perez", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-19)) },
                            new Client { FirstName = "Daniel", LastName = "Hall", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-18)) },
                            new Client { FirstName = "Lauren", LastName = "Young", DOB = DateOnly.FromDateTime(DateTime.Today.AddYears(-32)) }
                         );
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.GetBaseException().Message);
                    throw;
                }
                #endregion

                #region Seed Sample Data
                try
                {
                    string[] sessionTypes = new string[] { "Private", "Physio", "Semi-Private" };
                    string[] apparatuses = new string[] { "Arm Chair", "Arc Barrel", "BOSU", "Cadillac", "Chair", "Foot Corrector",
                                                          "Franklin Balls", "Ladder Barrel", "Mat", "PedOPul", "Reformer", "Spine Corrector",
                                                          "TRX", "Toe Gizmo"};
                    string[] props = new string[] { "Circle", "Foam Roller", "Jumpboard", "Mini Band", "Mini Stability Ball", "Push Through Bar", "Sling", "Sitfit / Wobbly Cushion",
                                                            "Spine Supporter", "Stability Ball", "Theraband", "Trapeze", "Wedge", "Yoga Block", "Towel", "Smart Spine Ball", "Short Box", "Long Box" };

                    if (!context.SessionTypes.Any())
                    {
                        //loop through the array of SessionType names 
                        foreach (string st in sessionTypes)
                        {
                            SessionType sessionType = new()
                            {
                                Name = st
                            };
                            context.SessionTypes.Add(sessionType);
                        }
                        context.SaveChanges();
                    }
                    if (!context.Apparatuses.Any())
                    {
                        //loop through the array of Apparatus names 
                        foreach (string a in apparatuses)
                        {
                            Apparatus apparatus = new()
                            {
                                Name = a
                            };
                            context.Apparatuses.Add(apparatus);
                        }
                        context.SaveChanges();
                    }
                    if (!context.Props.Any())
                    {
                        //loop through the array of Prop names 
                        foreach (string p in props)
                        {
                            Prop prop = new()
                            {
                                Name = p
                            };
                            context.Props.Add(prop);
                        }
                        context.SaveChanges();
                    }

                    if (!context.Sessions.Any())
                    {
                        var client1 = context.Clients.First();
                        var client2 = context.Clients.Skip(1).First();

                        var physioSession = context.SessionTypes.Skip(1).First();

                        var staff1 = context.Staffs.First();
                        var staff2 = context.Staffs.Skip(1).First();

                        context.Sessions.AddRange(
                        new Session
                        {
                            SessionDate = DateTime.Today,
                            SessionStatus = SessionStatus.Complete,
                            SessionTypeID = physioSession.ID,
                            AdminNote = "Out of town",
                            AdminInitial = "KP",
                            IsPaid = true,
                            IsCancelled = false,
                            ClientID = client1.ID,
                            StaffID = staff1.ID,
                            SessionPerWeek = 2,
                            HasNextAppointment = true,
                            HasCommProgress = true,
                            IsReferredExternally = false,
                            IsReadyToProgress = true,
                            IsCourseCorrectionNeed = false,
                            IsTeamConsult = false,
                            OngoingAmountUsed = 500,
                            InsuranceCompany = "ABC Insurance",
                            CoverageAmountPerYear = 2000,
                            PhysioTherapist = "John Doe",
                            CoverageResets = DateTime.Today.AddMonths(6),
                            CoverageShared = "No",
                            HasCommWithPhysio = true,
                            CommWithPhysio = CommWithPhysio.Email,
                            GearBar = 2,
                            StopperSetting = 3,
                            HeadRest = "Full",
                            StrapHandle = StrapHandle.Strap,
                            HasTowel = true,
                            HasPosturePillow = false,
                            HasHeadPad = true,
                            HasRubberPads = false,
                        },
                        new Session
                        {
                            SessionDate = DateTime.Today.AddDays(-3),
                            SessionStatus = SessionStatus.Complete,
                            SessionTypeID = physioSession.ID,
                            AdminNote = "Just got out of surgery",
                            AdminInitial = "ML",
                            IsPaid = true,
                            IsCancelled = false,
                            ClientID = client2.ID,
                            StaffID = staff1.ID,
                            SessionPerWeek = 1,
                            HasNextAppointment = false,
                            HasCommProgress = false,
                            IsReferredExternally = true,
                            IsReadyToProgress = false,
                            IsCourseCorrectionNeed = true,
                            IsTeamConsult = false,
                            OngoingAmountUsed = 300,
                            InsuranceCompany = "XYZ Insurance",
                            CoverageAmountPerYear = 1500,
                            PhysioTherapist = "Jane Smith",
                            CoverageResets = DateTime.Today.AddMonths(12),
                            CoverageShared = "Yes",
                            HasCommWithPhysio = true,
                            CommWithPhysio = CommWithPhysio.Email,
                            GearBar = 2,
                            StopperSetting = 3,
                            HeadRest = "Middle",
                            StrapHandle = StrapHandle.Strap,
                            HasTowel = true,
                            HasPosturePillow = false,
                            HasHeadPad = true,
                            HasRubberPads = false
                        },
                        new Session
                        {
                            SessionDate = DateTime.Today.AddDays(-7),
                            SessionStatus = SessionStatus.Complete,
                            SessionTypeID = physioSession.ID,
                            AdminNote = "Hello",
                            AdminInitial = "KP",
                            IsPaid = true,
                            IsCancelled = false,
                            ClientID = client1.ID,
                            StaffID = staff2.ID,
                            SessionPerWeek = 3,
                            HasNextAppointment = true,
                            HasCommProgress = true,
                            IsReferredExternally = false,
                            IsReadyToProgress = true,
                            IsCourseCorrectionNeed = false,
                            IsTeamConsult = true,
                            OngoingAmountUsed = 700,
                            InsuranceCompany = "ABC Insurance",
                            CoverageAmountPerYear = 2000,
                            PhysioTherapist = "John Doe",
                            CoverageResets = DateTime.Today.AddMonths(6),
                            CoverageShared = "No",
                            HasCommWithPhysio = true,
                            CommWithPhysio = CommWithPhysio.Phone,
                            GearBar = 2,
                            StopperSetting = 3,
                            HeadRest = "Posture Pillow",
                            StrapHandle = StrapHandle.Strap,
                            HasTowel = true,
                            HasPosturePillow = false,
                            HasHeadPad = true,
                            HasRubberPads = false
                        }
                        );
                        context.SaveChanges();
                    }


                    var session1 = context.Sessions.First();
                    var session2 = context.Sessions.Skip(1).First();
                    var session3 = context.Sessions.Skip(2).First();

                    if (!context.SessionSOAPs.Any())
                    {

                        var soap1 = new SessionSOAP
                        {
                            Goals = "Improve core strength and balance",
                            HealthHistory = "Lower back pain for 6 months.",
                            GeneralComments = "Motivated client.",
                            SubjectiveReports = "Pain worse after sitting.",
                            ObjectiveFindings = "Limited lumbar mobility.",
                            Plan = "Core strengthening + balance work.",
                            SessionID = session1.ID
                        };

                        var soap2 = new SessionSOAP
                        {
                            Goals = "Increase shoulder mobility",
                            HealthHistory = "Previous rotator cuff strain.",
                            GeneralComments = "Good compliance.",
                            SubjectiveReports = "Mild discomfort overhead.",
                            ObjectiveFindings = "Restricted abduction.",
                            Plan = "Gradual resistance progression.",
                            SessionID = session2.ID
                        };

                        var soap3 = new SessionSOAP
                        {
                            Goals = "Improve hip flexibility",
                            HealthHistory = "Tight hip flexors from long sitting.",
                            GeneralComments = "Athletic individual.",
                            SubjectiveReports = "Feels stiff in mornings.",
                            ObjectiveFindings = "Reduced hip extension.",
                            Plan = "Stretching + posterior chain strengthening.",
                            SessionID = session3.ID
                        };
                        context.SessionSOAPs.AddRange(soap1, soap2, soap3);
                        context.SaveChanges();
                    }
                    var apparatus1 = context.Apparatuses.First();
                    var apparatus2 = context.Apparatuses.Skip(1).First();
                    var apparatus3 = context.Apparatuses.Skip(2).First();

                    var prop1 = context.Props.First();
                    var prop2 = context.Props.Skip(1).First();
                    var prop3 = context.Props.Skip(2).First();

                    if (!context.SessionExercises.Any())
                    {
                        var exercises = new[]
                        {
                       new SessionExercise
                        {
                            ApparatusID = apparatus1.ID,
                            PropID = prop1.ID,
                            Spring = "1 3/4 spr (red, blue & white)",
                            Exercise = "ftwk #1-6",
                            Comments = "better at strighten legs fully but still needs reminders.",
                            SessionID = session1.ID
                        },
                            new SessionExercise
                        {
                            ApparatusID = apparatus2.ID,
                            PropID = prop2.ID,
                            Spring = "2 1/2 spr (2 red 1 blue)",
                            Exercise = "single leg #1",
                            Comments = "better core connection; less doming of abdominal wall",
                            SessionID = session1.ID
                        },new SessionExercise
                        {
                            ApparatusID = apparatus3.ID,
                            PropID = prop3.ID,
                            Spring = "1 1/4 spr (red & white)",
                            Exercise = "ft in straps - b&s, l&l, leg circles",
                            Comments = "Focus on form.",
                            SessionID = session1.ID
                        }, new SessionExercise
                        {
                            ApparatusID = apparatus1.ID,
                            PropID = prop1.ID,
                            Spring = "1 3/4 spr (red, blue & white)",
                            Exercise = "ftwk #1-6",
                            Comments = "better at strighten legs fully but still needs reminders.",
                            SessionID = session2.ID
                        }, new SessionExercise
                        {
                            ApparatusID = apparatus2.ID,
                            PropID = prop2.ID,
                            Spring = "2 1/2 spr (2 red 1 blue)",
                            Exercise = "single leg #1",
                            Comments = "better core connection; less doming of abdominal wall",
                            SessionID = session2.ID
                        }, new SessionExercise
                        {
                            ApparatusID = apparatus3.ID,
                            PropID = prop3.ID,
                            Spring = "1 1/4 spr (red & white)",
                            Exercise = "ft in straps - b&s, l&l, leg circles",
                            Comments = "Focus on form.",
                            SessionID = session2.ID
                        }, new SessionExercise
                        {
                            ApparatusID = apparatus1.ID,
                            PropID = prop1.ID,
                            Spring = "1 3/4 spr (red, blue & white)",
                            Exercise = "ftwk #1-6",
                            Comments = "better at strighten legs fully but still needs reminders.",
                            SessionID = session3.ID
                        }, new SessionExercise
                        {
                            ApparatusID = apparatus2.ID,
                            PropID = prop2.ID,
                            Spring = "2 1/2 spr (2 red 1 blue)",
                            Exercise = "single leg #1",
                            Comments = "better core connection; less doming of abdominal wall",
                            SessionID = session3.ID
                        },new SessionExercise
                        {
                            ApparatusID = apparatus3.ID,
                            PropID = prop3.ID,
                            Spring = "1 1/4 spr (red & white)",
                            Exercise = "ft in straps - b&s, l&l, leg circles",
                            Comments = "Focus on form.",
                            SessionID = session3.ID
                        }
                    };

                        foreach (var ex in exercises)
                        {
                            context.SessionExercises.Add(new SessionExercise
                            {
                                ApparatusID = ex.ApparatusID,
                                PropID = ex.PropID,
                                Spring = ex.Spring,
                                Exercise = ex.Exercise,
                                Comments = ex.Comments,
                                SessionID = ex.SessionID
                            });
                        }
                        context.SaveChanges();
                    }

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.GetBaseException().Message);
                    throw;
                }
                #endregion
            }
        }
    }
}
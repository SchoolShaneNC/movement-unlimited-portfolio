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
                           new Staff { FirstName = "Allison", LastName = "Kares", DepartmentID = 1, DOB = new DateOnly(1987, 5, 17) },
                           new Staff { FirstName = "Keith", LastName = "Pale", DepartmentID = 3, DOB = new DateOnly(1990, 01, 27) },
                           new Staff { FirstName = "Victoria", LastName = "Ramoso", DepartmentID = 2, DOB = new DateOnly(1999, 07, 21) },
                           new Staff { FirstName = "Morshy", LastName = "Laganas", DepartmentID = 3,DOB = new DateOnly(1990, 8, 18) },
                           new Staff { FirstName = "Shane", LastName = "Milton", DepartmentID = 2, DOB = new DateOnly(1987, 12, 12) },
                           new Staff { FirstName = "William", LastName = "Anwar", DepartmentID = 1, DOB = new DateOnly(1998, 11, 13) },
                           new Staff { FirstName = "Ghassan", LastName = "Abulaila", DepartmentID = 2, DOB = new DateOnly(1980, 7, 25) },
                           new Staff { FirstName = "Brayden", LastName = "Kallaumbah", DepartmentID = 1, DOB = new DateOnly(1986, 9, 3) }
                           );
                        context.SaveChanges();
                    }
                    if (!context.Clients.Any())
                    {
                        context.Clients.AddRange(
                            new Client { FirstName = "Emma", LastName = "Johnson", DOB = new DateOnly(1990, 5, 12) },
                            new Client { FirstName = "Liam", LastName = "Brown", DOB = new DateOnly(1987, 9, 3) },
                            new Client { FirstName = "Olivia", LastName = "Davis", DOB = new DateOnly(1995, 1, 22) },
                            new Client { FirstName = "Noah", LastName = "Wilson", DOB = new DateOnly(1982, 11, 14) },
                            new Client { FirstName = "Ava", LastName = "Taylor", DOB = new DateOnly(1993, 7, 30) },
                            new Client { FirstName = "Elijah", LastName = "Anderson", DOB = new DateOnly(1988, 2, 8) },
                            new Client { FirstName = "Sophia", LastName = "Thomas", DOB = new DateOnly(1996, 6, 19) },
                            new Client { FirstName = "James", LastName = "Moore", DOB = new DateOnly(1981, 12, 2) },
                            new Client { FirstName = "Isabella", LastName = "Martin", DOB = new DateOnly(1994, 8, 17) },
                            new Client { FirstName = "Benjamin", LastName = "Jackson", DOB = new DateOnly(1986, 4, 25) },
                            new Client { FirstName = "Mia", LastName = "White", DOB = new DateOnly(1991, 10, 6) },
                            new Client { FirstName = "Lucas", LastName = "Harris", DOB = new DateOnly(1983, 3, 15) },
                            new Client { FirstName = "Charlotte", LastName = "Clark", DOB = new DateOnly(1997, 9, 28) },
                            new Client { FirstName = "Henry", LastName = "Lewis", DOB = new DateOnly(1989, 1, 9) },
                            new Client { FirstName = "Amelia", LastName = "Walker", DOB = new DateOnly(1992, 5, 4) },
                            new Client { FirstName = "Alexander", LastName = "Hall", DOB = new DateOnly(1984, 7, 21) },
                            new Client { FirstName = "Harper", LastName = "Allen", DOB = new DateOnly(1998, 2, 11) },
                            new Client { FirstName = "Daniel", LastName = "Young", DOB = new DateOnly(1980, 6, 13) },
                            new Client { FirstName = "Evelyn", LastName = "Hernandez", DOB = new DateOnly(1993, 11, 7) },
                            new Client { FirstName = "Matthew", LastName = "King", DOB = new DateOnly(1985, 4, 18) },
                            new Client { FirstName = "Abigail", LastName = "Wright", DOB = new DateOnly(1996, 12, 24) },
                            new Client { FirstName = "Joseph", LastName = "Lopez", DOB = new DateOnly(1987, 8, 1) },
                            new Client { FirstName = "Emily", LastName = "Hill", DOB = new DateOnly(1994, 3, 27) },
                            new Client { FirstName = "Samuel", LastName = "Scott", DOB = new DateOnly(1982, 9, 10) },
                            new Client { FirstName = "Ella", LastName = "Green", DOB = new DateOnly(1997, 6, 5) },
                            new Client { FirstName = "David", LastName = "Adams", DOB = new DateOnly(1981, 10, 16) },
                            new Client { FirstName = "Scarlett", LastName = "Baker", DOB = new DateOnly(1995, 1, 3) },
                            new Client { FirstName = "Andrew", LastName = "Gonzalez", DOB = new DateOnly(1986, 7, 29) },
                            new Client { FirstName = "Grace", LastName = "Nelson", DOB = new DateOnly(1992, 4, 20) },
                            new Client { FirstName = "Joshua", LastName = "Carter", DOB = new DateOnly(1983, 12, 8) }
                         );
                        context.SaveChanges();
                    }
                    if (!context.Helps.Any())
                    {
                        context.Helps.AddRange(
                            new Help
                            {
                                Title = "Getting Started",
                                Category = "General",
                                Description = @"<p><strong>How do I log in?</strong></p>
						                        <p>Enter your username and password on the login page, then click <strong>Login</strong>.</p>

						                        <p><strong>What can I do after logging in?</strong></p>
						                        <p>You can manage clients, create sessions, track records, and generate reports.</p>"
                            },
                             new Help
                             {
                                 Title = "Buttons and Icons",
                                 Category = "UI",
                                 Description = @"<ul class=""ps-3"">
							                        <li class=""mb-2"">
								                        <span class=""btn btn-success btn-sm"" style=""pointer-events:none;"">+ Create</span>
								                        – Add new client/session records.
							                        </li>
							                        <li class=""mb-2"">
								                        <span class=""btn btn-list btn-sm"" style=""pointer-events:none;"">
									                        <i class=""bi bi-pencil-square""></i>
								                        </span>
								                        – Edit existing information.
							                        </li>
							                        <li class=""mb-2"">
								                        <span class=""btn btn-list btn-sm"" style=""pointer-events:none;"">
									                        <i class=""bi bi-person-square""></i>
								                        </span>
								                        – View client information.
							                        </li>
							                        <li class=""mb-2"">
								                        <span class=""btn btn-list btn-sm"" style=""pointer-events:none;"">
									                        <i class=""bi bi-layout-text-sidebar-reverse""></i>
								                        </span>
								                        – View session information.
							                        </li>
						                        </ul>"

                             }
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
                        var client3 = context.Clients.Skip(2).First();
                        var client4 = context.Clients.Skip(3).First();


                        var privateSession = context.SessionTypes.First();
                        var physioSession = context.SessionTypes.Skip(1).First();
                        var semiPrivateSession = context.SessionTypes.Skip(2).First();

                        var staff1 = context.Staffs.First();
                        var staff2 = context.Staffs.Skip(1).First();
                        var staff3 = context.Staffs.Skip(2).First();

                        context.Sessions.AddRange(
                        new Session
                        {
                            SessionDate = DateTime.Today,
                            SessionStatus = SessionStatus.Archived,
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
                            SessionStatus = SessionStatus.Archived,
                            SessionTypeID = privateSession.ID,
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
                            SessionStatus = SessionStatus.Archived,
                            SessionTypeID = privateSession.ID,
                            AdminNote = "Out of town",
                            AdminInitial = "KP",
                            IsPaid = true,
                            IsCancelled = false,
                            ClientID = client3.ID,
                            StaffID = staff2.ID,
                            SessionPerWeek = 3,
                            HasNextAppointment = true,
                            HasCommProgress = true,
                            IsReferredExternally = false,
                            IsReadyToProgress = true,
                            IsCourseCorrectionNeed = false,
                            IsTeamConsult = true,
                            GearBar = 2,
                            StopperSetting = 3,
                            HeadRest = "Posture Pillow",
                            StrapHandle = StrapHandle.Strap,
                            HasTowel = true,
                            HasPosturePillow = false,
                            HasHeadPad = true,
                            HasRubberPads = false
                        },
                        new Session
                        {
                            SessionDate = DateTime.Today.AddDays(-3),
                            SessionStatus = SessionStatus.Archived,
                            SessionTypeID = privateSession.ID,
                            AdminNote = "Just got out of surgery",
                            AdminInitial = "ML",
                            IsPaid = true,
                            IsCancelled = false,
                            ClientID = client4.ID,
                            StaffID = staff1.ID,
                            SessionPerWeek = 1,
                            HasNextAppointment = false,
                            HasCommProgress = false,
                            IsReferredExternally = true,
                            IsReadyToProgress = false,
                            IsCourseCorrectionNeed = true,
                            IsTeamConsult = false,
                            GearBar = 2,
                            StopperSetting = 3,
                            HeadRest = "Middle",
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
                    var session4 = context.Sessions.Skip(3).First();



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

                        var soap4 = new SessionSOAP
                        {
                            Goals = "Improve hip flexibility",
                            HealthHistory = "Tight hip flexors from long sitting.",
                            GeneralComments = "Athletic individual.",
                            SubjectiveReports = "Feels stiff in mornings.",
                            ObjectiveFindings = "Reduced hip extension.",
                            Plan = "Stretching + posterior chain strengthening.",
                            SessionID = session4.ID
                        };
                        context.SessionSOAPs.AddRange(soap1, soap2, soap3, soap4);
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
                        },
                            new SessionExercise
                        {
                            ApparatusID = apparatus2.ID,
                            PropID = prop2.ID,
                            Spring = "2 1/2 spr (2 red 1 blue)",
                            Exercise = "single leg #1",
                            Comments = "better core connection; less doming of abdominal wall",
                            SessionID = session4.ID
                        },new SessionExercise
                        {
                            ApparatusID = apparatus3.ID,
                            PropID = prop3.ID,
                            Spring = "1 1/4 spr (red & white)",
                            Exercise = "ft in straps - b&s, l&l, leg circles",
                            Comments = "Focus on form.",
                            SessionID = session4.ID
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
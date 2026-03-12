using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.Utilities;
using MovementUnlimited_Remake.ViewModels;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;


namespace MovementUnlimited_Remake.Controllers
{
    public class SessionController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;

        public SessionController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: Session
        public async Task<IActionResult> Index(string? SearchString, DateTime? startDate, DateTime? endDate, int? ClientID,
            int? StaffID, int? page, int? pageSizeID,
            string? actionButton, string sortDirection = "asc", string sortField = "Client.FirstName")
        {
            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "SessionDate", "Client.SummaryName" };

            //Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;
            //Then in each "test" for filtering, add to the count of Filters applied

            PopulateDropDownLists();

            var sessions = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .AsNoTracking();

            if (!String.IsNullOrEmpty(SearchString))
            {
                string search = SearchString.ToUpper();

                sessions = sessions.Where(p =>
                    p.Client.FirstName.ToUpper().StartsWith(search));
                numberFilters++;
            }
            if (StaffID.HasValue)
            {
                sessions = sessions.Where(p => p.StaffID == StaffID);
                numberFilters++;
            }
            if (startDate.HasValue)
            {
                sessions = sessions.Where(s => s.SessionDate >= startDate.Value);
                numberFilters++;
            }
            if (endDate.HasValue)
            {
                var endOfDay = endDate.Value.Date.AddDays(1);
                sessions = sessions.Where(s => s.SessionDate < endOfDay);
                numberFilters++;
            }
            //Give feedback about the state of the filters
            if (numberFilters != 0)
            {
                //Toggle the Open/Closed state of the collapse depending on if we are filtering
                ViewData["Filtering"] = " btn-danger";
                //Show how many filters have been applied
                ViewData["numberFilters"] = "(" + numberFilters.ToString()
                    + " Filter" + (numberFilters > 1 ? "s" : "") + " Applied)";
                //Keep the Bootstrap collapse open
                @ViewData["ShowFilter"] = " show";

            }
            //Before we sort, see if we have called for a change of filtering or sorting
            if (!String.IsNullOrEmpty(actionButton)) //Form Submitted!
            {
                page = 1;//Reset page to start

                if (sortOptions.Contains(actionButton))//Change of sort is requested
                {
                    if (actionButton == sortField) //Reverse order on same field
                    {
                        sortDirection = sortDirection == "asc" ? "desc" : "asc";
                    }
                    sortField = actionButton;//Sort by the button clicked
                }
            }
            //Now we know which field and direction to sort by
            if (sortField == "Client.SummaryName")
            {
                if (sortDirection == "asc")
                {
                    sessions = sessions
                        .OrderBy(w => w.Client.FirstName)
                        .ThenBy(w => w.Client.LastName);
                }
                else
                {
                    sessions = sessions
                        .OrderByDescending(p => p.Client.FirstName)
                        .ThenByDescending(p => p.Client.LastName);
                }
            }
            else
            {
                if (sortDirection == "asc")
                {
                    sessions = sessions
                        .OrderBy(p => p.SessionDate);
                }
                else
                {
                    sessions = sessions
                        .OrderByDescending(p => p.SessionDate);
                }
            }
            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            /*            var movementUnlimitedContext = _context.Sessions
                            .Include(s => s.Staff)
                            .Include(s => s.Client)
                            .Include(s => s.SessionType);
                        return View(await movementUnlimitedContext.ToListAsync());*/
            //Handle Paging
            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Session>.CreateAsync(sessions.AsNoTracking(), page ?? 1, pageSize);

            return View(pagedData);

        }
        // GET: Session/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Apparatus)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Prop)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // GET: Session/Create
        public IActionResult Create(Template template, Session session)
        {
            {

                var now = DateTime.Now;
                var vm = new SessionExerciseVM
                {
                    Session = new Session
                    {
                        SessionStatus = SessionStatus.Complete,
                        Template = template,
                        SessionDate = DateTime.Today
                    },
                    SessionSOAP = new SessionSOAP(),
                    SessionExercises = new List<SessionExercise> { new SessionExercise() }
                };

                //logic so when template is selected, it will select the right session type
                if (template == Template.Physio)
                {
                    vm.Session.SessionTypeID = (int)_context.SessionTypes.FirstOrDefault(st => st.Name == "Physio")?.ID;
                }
                else if (template == Template.Private)
                {
                    vm.Session.SessionTypeID = (int)(_context.SessionTypes.FirstOrDefault(st => st.Name == "Private")?.ID);
                }
                else
                {
                    vm.Session.SessionTypeID = 0;
                }

                ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
                ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs);
                ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
                ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
                ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
                ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
                ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
                ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
                ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));

                return View(vm);
            }
        }

        //Download to Excel file
        public IActionResult DownloadSessions()
        {
            //Get the Sesions
            var appts = from a in _context.Sessions
                        .Include(a => a.SessionType)
                        .Include(a => a.Staff)
                        .Include(p => p.Client)
                        orderby a.SessionDate descending
                        select new
                        {
                            Date = a.SessionDate.ToShortDateString(),
                            status = a.SessionStatus,
                            Client = a.Client.SummaryName,
                            Staff = a.Staff.FormalName,
                        };
            //How many rows?
            int numRows = appts.Count();

            if (numRows > 0) //We have data
            {
                //Create a new spreadsheet from scratch.
                using (ExcelPackage excel = new ExcelPackage())
                {

                    //Note: you can also pull a spreadsheet out of the database if you
                    //have saved it in the normal way we do, as a Byte Array in a Model
                    //such as the UploadedFile class.
                    //
                    // Suppose...
                    //
                    // var theSpreadsheet = _context.UploadedFiles.Include(f => f.FileContent).Where(f => f.ID == id).SingleOrDefault();
                    //
                    //    //Pass the Byte[] FileContent to a MemoryStream
                    //
                    // using (MemoryStream memStream = new MemoryStream(theSpreadsheet.FileContent.Content))
                    // {
                    //     ExcelPackage package = new ExcelPackage(memStream);
                    // }

                    var workSheet = excel.Workbook.Worksheets.Add("Appointments");

                    //Note: Cells[row, column]
                    workSheet.Cells[3, 1].LoadFromCollection(appts, true);

                    //Style first column for dates
                    workSheet.Column(1).Style.Numberformat.Format = "yyyy-mm-dd";

                    /*//Style fee column for currency
                    workSheet.Column(4).Style.Numberformat.Format = "###,##0.00";*/

                    //Note: You can define a BLOCK of cells: Cells[startRow, startColumn, endRow, endColumn]
                    //Make Date and Patient Bold
                    workSheet.Cells[4, 1, numRows + 3, 2].Style.Font.Bold = true;

                    workSheet.Cells[numRows + 4, 3].Value = "Total Staff:";
                    workSheet.Cells[numRows + 4, 3].Style.Font.Bold = true;
                    //Count the number of staff
                    using (ExcelRange totalStaffCell = workSheet.Cells[numRows + 4, 4])
                    {
                        totalStaffCell.Formula = "COUNTA(" + workSheet.Cells[4, 4].Address + ":" + workSheet.Cells[numRows + 3, 4].Address + ")";
                        totalStaffCell.Style.Font.Bold = true;
                        totalStaffCell.Style.Numberformat.Format = "0"; // plain number
                    }
                    //Note: these are fine if you are only 'doing' one thing to the range of cells.
                    //Otherwise you should USE a range object for efficiency
                    /*using (ExcelRange totalfees = workSheet.Cells[numRows + 4, 4])//
                    {
                        totalfees.Formula = "Sum(" + workSheet.Cells[4, 4].Address + ":" + workSheet.Cells[numRows + 3, 4].Address + ")";
                        totalfees.Style.Font.Bold = true;
                        totalfees.Style.Numberformat.Format = "$###,##0.00";
                    }*/

                    //Set Style and backgound colour of headings
                    using (ExcelRange headings = workSheet.Cells[3, 1, 3, 7])
                    {
                        headings.Style.Font.Bold = true;
                        var fill = headings.Style.Fill;
                        fill.PatternType = ExcelFillStyle.Solid;
                        fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#624b78"));
                    }

                    ////Boy those notes are BIG!
                    ////Lets put them in comments instead.
                    //for (int i = 4; i < numRows + 4; i++)
                    //{
                    //    using (ExcelRange Rng = workSheet.Cells[i, 7])
                    //    {
                    //        string[] commentWords = Rng.Value.ToString().Split(' ');
                    //        Rng.Value = commentWords[0] + "...";
                    //        //This LINQ adds a newline every 7 words
                    //        string comment = string.Join(Environment.NewLine, commentWords
                    //            .Select((word, index) => new { word, index })
                    //            .GroupBy(x => x.index / 7)
                    //            .Select(grp => string.Join(" ", grp.Select(x => x.word))));
                    //        ExcelComment cmd = Rng.AddComment(comment, "Apt. Notes");
                    //        cmd.AutoFit = true;
                    //    }
                    //}

                    //Autofit columns
                    workSheet.Cells.AutoFitColumns();
                    //Note: You can manually set width of columns as well
                    //workSheet.Column(7).Width = 12;

                    //Add a title and timestamp at the top of the report
                    workSheet.Cells[1, 1].Value = "Appointment Report";
                    using (ExcelRange Rng = workSheet.Cells[1, 1, 1, 7])
                    {
                        Rng.Merge = true; //Merge columns start and end range
                        Rng.Style.Font.Bold = true; //Font should be bold
                        Rng.Style.Font.Size = 18;
                        Rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }
                    //Since the time zone where the server is running can be different, adjust to 
                    //Local for us.
                    DateTime utcDate = DateTime.UtcNow;
                    TimeZoneInfo esTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                    DateTime localDate = TimeZoneInfo.ConvertTimeFromUtc(utcDate, esTimeZone);
                    using (ExcelRange Rng = workSheet.Cells[2, 7])
                    {
                        Rng.Value = "Created: " + localDate.ToShortTimeString() + " on " +
                            localDate.ToShortDateString();
                        Rng.Style.Font.Bold = true; //Font should be bold
                        Rng.Style.Font.Size = 12;
                        Rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }

                    //Ok, time to download the Excel

                    try
                    {
                        Byte[] theData = excel.GetAsByteArray();
                        string filename = "Appointments.xlsx";
                        string mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        return File(theData, mimeType, filename);
                    }
                    catch (Exception)
                    {
                        return BadRequest("Could not build and download the file.");
                    }
                }
            }
            return NotFound("No data.");
        }


        //Insert to database from Excel file
        [HttpPost]
        public async Task<IActionResult> InsertFromExcel(IFormFile theExcel, int clientID)
        {
            string feedBack = string.Empty;
            if (theExcel == null || theExcel.Length == 0)
            {
                // No file uploaded — just return a friendly message
                feedBack = "No file uploaded. Nothing to import.";
                TempData["Feedback"] = feedBack;
                return RedirectToAction(nameof(Index), new { clientID });
            }

            if (theExcel != null)
            {
                string mimeType = theExcel.ContentType;
                long fileLength = theExcel.Length;

                if (!(mimeType == "" || fileLength == 0)) //File exists
                {
                    if (mimeType.Contains("excel") || mimeType.Contains("spreadsheet"))
                    {
                        ExcelPackage excel;
                        using (var memoryStream = new MemoryStream())
                        {
                            await theExcel.CopyToAsync(memoryStream);
                            excel = new ExcelPackage(memoryStream);
                        }

                        var workSheet = excel.Workbook.Worksheets[0];
                        var start = workSheet.Dimension.Start;
                        var end = workSheet.Dimension.End;
                        int successCount = 0;
                        int errorCount = 0;

                        //Check header
                        if (workSheet.Cells[1, 1].Text.Trim().ToLower() == "admin notes")
                        {
                            Session session = new Session();
                            session.ClientID = clientID;
                            session.SessionTypeID = 1;
                            session.SessionSOAP = new SessionSOAP();
                            session.SessionExercises = new List<SessionExercise>();
                            string fullName = workSheet.Cells[8, 2].Text.Trim();
                            var names = fullName.Split(' ');
                            string firstName = names[0];
                            string lastName = names.Length > 1 ? names[1] : "";

                            var staff = _context.Staffs
                                .FirstOrDefault(s => fullName.Contains(s.FirstName) && fullName.Contains(s.LastName));

                            if (staff == null)
                                throw new Exception("Staff not found in database.");

                            session.StaffID = staff.ID;

                            try
                            {
                                session.AdminNote = workSheet.Cells[1, 2].Text;
                                session.IsPaid = workSheet.Cells[1, 5].Text.ToLower() == "true";
                                session.AdminInitial = workSheet.Cells[2, 2].Text;

                                session.HasNextAppointment = workSheet.Cells[4, 1].Text.ToLower() == "true";
                                session.HasCommProgress = workSheet.Cells[5, 1].Text.ToLower() == "true";
                                session.IsReferredExternally = workSheet.Cells[6, 1].Text.ToLower() == "true";

                                session.IsReadyToProgress = workSheet.Cells[4, 3].Text.ToLower() == "true";
                                session.IsCourseCorrectionNeed = workSheet.Cells[5, 3].Text.ToLower() == "true";
                                session.IsTeamConsult = workSheet.Cells[6, 3].Text.ToLower() == "true";

                                session.ReferredBy = workSheet.Cells[7, 2].Text;
                                session.HasCommWithPhysio = workSheet.Cells[8, 3].Text.ToLower() == "true";
                                string commText = workSheet.Cells[8, 5].Text;

                                if (Enum.TryParse(commText, true, out CommWithPhysio comm))
                                {
                                    session.CommWithPhysio = comm;
                                }

                                //session.Staff.FirstName = workSheet.Cells[8, 2].Text;
                                session.SessionDate = workSheet.Cells[9, 2].GetValue<DateTime>();

                                int sessionPerWeek;
                                if (int.TryParse(workSheet.Cells[9, 4].Text, out sessionPerWeek))
                                    session.SessionPerWeek = sessionPerWeek;

                                session.SessionSOAP.Goals = workSheet.Cells[10, 2].Text;
                                session.SessionSOAP.HealthHistory = workSheet.Cells[12, 2].Text;
                                session.SessionSOAP.GeneralComments = workSheet.Cells[14, 2].Text;
                                session.SessionSOAP.SubjectiveReports = workSheet.Cells[16, 2].Text;
                                session.SessionSOAP.ObjectiveFindings = workSheet.Cells[21, 2].Text;
                                session.SessionSOAP.Plan = workSheet.Cells[24, 2].Text;

                                int gearBar;
                                if (int.TryParse(workSheet.Cells[27, 1].Text, out gearBar))
                                    session.GearBar = gearBar;

                                int stopper;
                                if (int.TryParse(workSheet.Cells[27, 3].Text, out stopper))
                                    session.StopperSetting = stopper;

                                session.HeadRest = workSheet.Cells[24, 5].Text;
                                string strapText = workSheet.Cells[24, 7].Text;

                                if (Enum.TryParse(strapText, true, out StrapHandle strap))
                                {
                                    session.StrapHandle = strap;
                                }

                                session.HasTowel = workSheet.Cells[28, 1].Text.ToLower() == "true";
                                session.HasPosturePillow = workSheet.Cells[28, 3].Text.ToLower() == "true";
                                session.HasHeadPad = workSheet.Cells[28, 5].Text.ToLower() == "true";
                                session.HasRubberPads = workSheet.Cells[28, 7].Text.ToLower() == "true";

                                //Multiple Exercises
                                for (int row = 30; row <= end.Row; row++)
                                {
                                    //Skip empty exercise rows
                                    if (string.IsNullOrWhiteSpace(workSheet.Cells[row, 1].Text))
                                        continue;

                                    string apparatusName = workSheet.Cells[row, 1].Text;
                                    string propName = workSheet.Cells[row, 2].Text;
                                    string exerciseName = workSheet.Cells[row, 3].Text;
                                    string spring = workSheet.Cells[row, 4].Text;
                                    string comments = workSheet.Cells[row, 5].Text;

                                    var apparatus = _context.Apparatuses.FirstOrDefault(a => a.Name == apparatusName);
                                    if (apparatus == null)
                                    {
                                        apparatus = new Apparatus { Name = apparatusName };
                                        _context.Apparatuses.Add(apparatus);
                                        _context.SaveChanges();
                                    }

                                    var prop = _context.Props.FirstOrDefault(p => p.Name == propName);
                                    if (prop == null)
                                    {
                                        prop = new Prop { Name = propName };
                                        _context.Props.Add(prop);
                                        _context.SaveChanges();
                                    }

                                    //Create the SessionExercise
                                    SessionExercise exercise = new SessionExercise
                                    {
                                        ApparatusID = apparatus.ID,
                                        PropID = prop.ID,
                                        Exercise = exerciseName,
                                        Spring = spring,
                                        Comments = comments
                                    };

                                    session.SessionExercises.Add(exercise);
                                }

                                _context.Sessions.Add(session);
                                _context.SaveChanges();
                                successCount++;
                            }
                            catch (DbUpdateException dex)
                            {
                                errorCount++;
                                if (dex.GetBaseException().Message.Contains("UNIQUE constraint failed"))
                                    feedBack += "Error: Session record was rejected as a duplicate.<br />";
                                else
                                    feedBack += "Error: Session record caused a database error.<br />";

                                if (_context.Entry(session).State != EntityState.Detached)
                                    _context.Remove(session);
                            }
                            catch (Exception ex)
                            {
                                errorCount++;
                                if (ex.GetBaseException().Message.Contains("correct format"))
                                    feedBack += "Error: Session record was rejected because it was not in the correct format.<br />";
                                else
                                    feedBack += "Error: Session record caused an error.<br />";
                            }
                            feedBack += "Finished Importing " + (successCount + errorCount).ToString() +
                                        " Records with " + successCount.ToString() + " inserted and " +
                                        errorCount.ToString() + " rejected";
                        }
                        else
                        {
                            feedBack = "Error: You may have selected the wrong file to upload.<br /> " +
                                       "Remember, you must have the heading 'Admin Notes' in the first cell of the first row.";
                        }
                    }
                    else
                    {
                        feedBack = "Error: That file is not an Excel spreadsheet.";
                    }
                }
                else
                {
                    feedBack = "Error: file appears to be empty";
                }
            }
            else
            {
                feedBack = "Error: No file uploaded";
            }

            TempData["Feedback"] = feedBack + "<br />";

            return RedirectToAction(nameof(Index), new { clientID });
        }

        // POST: Session/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionExerciseVM vm)
        {

            try
            {

                if (ModelState.IsValid)
                {

                    _context.Add(vm.Session);
                    await _context.SaveChangesAsync();


                    vm.SessionSOAP.SessionID = vm.Session.ID;
                    _context.Add(vm.SessionSOAP);
                    await _context.SaveChangesAsync();


                    // Save exercises
                    foreach (var ex in vm.SessionExercises.Where(e => !string.IsNullOrWhiteSpace(e.Exercise)))
                    {
                        ex.SessionID = vm.Session.ID;
                        _context.Add(ex);

                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));

                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }



            foreach (var error in ModelState)
            {
                Console.WriteLine($"{error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
            }

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));

            return View(vm);
        }


        // GET: Session/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }
            var vm = new SessionExerciseVM
            {
                Session = session,
                SessionSOAP = session.SessionSOAP,
                SessionExercises = session.SessionExercises.ToList()
            };

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB", session.ClientID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName", session.StaffID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Goals");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "HealthHistory");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "SubjectiveReports");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "ObjectiveFindings");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Plan");
            ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
            ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));

            return View(vm);
        }

        // POST: Session/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SessionExerciseVM vm)
        {
            if (id != vm.Session.ID)
            {
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    // Update session
                    _context.Update(vm.Session);
                    await _context.SaveChangesAsync();

                    // Update SOAP
                    vm.SessionSOAP.SessionID = vm.Session.ID;
                    _context.Update(vm.SessionSOAP);
                    await _context.SaveChangesAsync();

                    var existingExercises = _context.SessionExercises
                        .Where(e => e.SessionID == vm.Session.ID).ToList();

                    // Delete removed exercises
                    foreach (var ex in existingExercises)
                    {
                        if (!vm.SessionExercises.Any(e => e.ID == ex.ID))
                            _context.SessionExercises.Remove(ex);
                    }

                    // Add or update exercises
                    foreach (var ex in vm.SessionExercises)
                    {
                        ex.SessionID = vm.Session.ID;

                        if (ex.ID == 0)
                            _context.SessionExercises.Add(ex);
                        else
                            _context.SessionExercises.Update(ex);
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));

                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SessionExists(vm.Session.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
            ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
            return View(vm);
        }

        // GET: Session/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST: Session/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session != null)
            {
                _context.Sessions.Remove(session);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        private SelectList ClientSelectList(int? id)
        {
            var dQuery = from d in _context.Clients
                         orderby d.LastName, d.FirstName
                         select d;
            return new SelectList(dQuery, "ID", "SummaryName", id);
        }
        private SelectList StaffSelectList(int? id)
        {
            var dQuery = from d in _context.Staffs
                         orderby d.LastName, d.FirstName
                         select d;
            return new SelectList(dQuery, "ID", "FormalName", id);
        }
        private void PopulateDropDownLists(Session? session = null)
        {
            ViewData["StaffID"] = StaffSelectList(session?.StaffID);
            ViewData["ClientID"] = ClientSelectList(session?.ClientID);
        }
        private bool SessionExists(int id)
        {
            return _context.Sessions.Any(e => e.ID == id);
        }


        public IActionResult ExportSessionPDF(int sessionId)
        {
            var session = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Apparatus)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Prop)
                .FirstOrDefault(s => s.ID == sessionId);


            if (session == null) return NotFound("Session not found.");

            byte[] pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header().AlignCenter().Text("Session Report").FontSize(20).Bold();

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                        });

                            table.Header(header =>
                            {
                                header.Cell().Background("#624b78").Padding(4).Text("Name").FontColor("#FFFFFF").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Description").FontColor("#FFFFFF").Bold();
                            });

                            table.Cell().BorderBottom(1).Padding(5).Text("Client Name");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.Client.SummaryName);
                            table.Cell().BorderBottom(1).Padding(5).Text("Formal Name");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.Staff.FormalName);
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Date");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionDate.ToString("MMMM dd, yyyy"));
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Status");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionStatus);
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Type");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionType.Name);
                            table.Cell().BorderBottom(1).Padding(5).Text("Admin Note");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.AdminNote);
                            table.Cell().BorderBottom(1).Padding(5).Text("Admin Initial");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.AdminInitial);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Paid");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsPaid);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Cancelled");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsCancelled);
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Per Week");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionPerWeek);
                            table.Cell().BorderBottom(1).Padding(5).Text("Has Next Appointment");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.HasNextAppointment);
                            table.Cell().BorderBottom(1).Padding(5).Text("Has Comm Progress");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.HasCommProgress);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Referred Externally");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsReferredExternally);
                            table.Cell().BorderBottom(1).Padding(5).Text("Referred By");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.ReferredBy);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Ready To Progress");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsReadyToProgress);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Course Correction Need");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsCourseCorrectionNeed);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Team Consult");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsTeamConsult);
                            table.Cell().BorderBottom(1).Padding(5).Text("Ongoing Amount Used");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.OngoingAmountUsed);
                            table.Cell().BorderBottom(1).Padding(5).Text("Insurance Company");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.InsuranceCompany);
                            table.Cell().BorderBottom(1).Padding(5).Text("Coverage Amount Per Year");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CoverageAmountPerYear);
                            table.Cell().BorderBottom(1).Padding(5).Text("PhysioTherapist");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.PhysioTherapist);
                            table.Cell().BorderBottom(1).Padding(5).Text("Coverage Resets");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CoverageResets);
                            table.Cell().BorderBottom(1).Padding(5).Text("Coverage Shared");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CoverageShared);
                            table.Cell().BorderBottom(1).Padding(5).Text("Had Communication With Physio?");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.HasCommWithPhysio);
                            table.Cell().BorderBottom(1).Padding(5).Text("Communication with Physio by:");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CommWithPhysio);
                            table.Cell().BorderBottom(1).Padding(5).Text("Goals");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.Goals);
                            table.Cell().BorderBottom(1).Padding(5).Text("Health History");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.HealthHistory);
                            table.Cell().BorderBottom(1).Padding(5).Text("General Comments");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.GeneralComments);
                            table.Cell().BorderBottom(1).Padding(5).Text("Subjective Reports");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.SubjectiveReports);
                            table.Cell().BorderBottom(1).Padding(5).Text("Objective Findings");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.ObjectiveFindings);
                            table.Cell().BorderBottom(1).Padding(5).Text("Plan");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.Plan);
                            table.Cell().BorderBottom(1).Padding(5).Text("General Comments");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.GeneralComments);

                        });
                        column.Item().PaddingVertical(15);

                        // -------- SECOND TABLE (Exercises) --------
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#624b78").Padding(4).Text("Exercise").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Apparatus").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Prop").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Spring").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Comments").Bold();
                            });

                            foreach (var ex in session.SessionExercises)
                            {
                                table.Cell().Padding(4).Text(ex.Exercise);
                                table.Cell().Padding(4).Text(ex.Apparatus?.Name ?? "");
                                table.Cell().Padding(4).Text(ex.Prop?.Name ?? "");
                                table.Cell().Padding(4).Text(ex.Spring);
                                table.Cell().Padding(4).Text(ex.Comments);
                            }
                        });
                    });

                    page.Footer().AlignRight().Text("Created: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm")).FontSize(10);
                });

            }).GeneratePdf();

            return File(pdf, "application/pdf", "Session.pdf");
        }
    }
}

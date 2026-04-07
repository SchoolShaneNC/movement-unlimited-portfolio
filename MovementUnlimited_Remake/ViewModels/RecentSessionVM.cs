using MovementUnlimited_Remake.Models;
using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.ViewModels
{
    public class RecentSessionVM
    {
        [Display(Name = "Recent Sessions")]
        public List<Session> RecentSessions { get; set; } = [];

        [Display(Name = "Total Clients")]
        public int TotalClients { get; set; }

        [Display(Name = "Total Sessions")]
        public int TotalSessions { get; set; }


        [Display(Name = "Complete Sessions")]
        public int CompletedSessions { get; set; }

        [Display(Name = "Incomplete Sessions")]
        public int IncompleteSessions { get; set; }

        [Display(Name = "Archive Sessions")]
        public int ArchivedSessions { get; set; }

        [Display(Name = "Today's Sessions")]
        public int SessionsToday { get; set; }

    }
}

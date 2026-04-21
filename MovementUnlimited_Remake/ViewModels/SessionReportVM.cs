using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.Utilities;

namespace MovementUnlimited_Remake.ViewModels
{
    public class SessionReportVM
    {

        public PaginatedList<Session> Sessions { get; set; }

        public int? ClientID { get; set; }
        public int? StaffID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string SessionType { get; set; }
        public string SearchClient { get; set; }
        public int TotalSessions { get; set; }

        public Dictionary<string, int> SessionTypeCounts { get; set; }
        public Dictionary<string, double> SessionTypePercentages { get; set; }

        public List<(string Day, int Count)> TopDays { get; set; } = new();
        public List<(string Month, int Count)> TopMonths { get; set; } = new();
        public List<(string Day, int Count)> AllTopDays { get; set; } = new();
        public List<(string Month, int Count)> AllTopMonths { get; set; } = new();

        public List<(string Equipment, int Count)> TopEquipment { get; set; } = new();
        public List<(string Equipment, int Count)> AllEquipment { get; set; } = new();

        public List<string> AllSessionTypes { get; set; }

        public string PeakHourRange { get; set; }
    }
}

using MovementUnlimited_Remake.Models;
using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.ViewModels
{
    public class RecentSessionVM
    {
        [Display(Name = "Recent Sessions")]
        public List<Session> RecentSessions { get; set; } = [];

    }
}

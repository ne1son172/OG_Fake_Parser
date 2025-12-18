using System;

namespace OG_Fake_Parser.Models
{
    public class TogglEntry
    {
        // == Example of entry from TOGGL.csv ==
        // [X] Email, "akistenevjk83@gmail.com"
        // [X] Client, ""
        // [1] Project, "Health_Basic"
        // [X] Task, ""
        // [2] Description, "Morning"
        // [X] Billable, "No"
        // [3] Start date, "2025-10-14"
        // [4] Start time, "09:12:51"
        // [5] End date, "2025-10-14"
        // [6] End time, "10:50:11" 
        // [7] Duration, "01:37:20"
        // [8] Tags, ""
        public string Project { get; set; }
        public string Description { get; set; }        
        public DateTime StartDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration { get; set; }
        public string Tag { get; set; }

    }
}

using System;

namespace OG_Fake_Parser.Models
{
    public class TogglEntry
    {
        public string Description { get; set; }
        public string Project { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TimeSpan Duration { get; set; }

        //Email,Client,Project,Task,Description,Billable,Start date,Start time,End date,End time,Duration,Tags
    }
}

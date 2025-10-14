using System;

namespace MunicipalServicesApp.Models
{
    public class EventItem
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Priority { get; set; } // High / Medium / Low
        public string Description { get; set; }
    }
}


using System;
using System.Collections.Generic;

namespace MiniEventRegBackend.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxAttendees { get; set; }
        public ICollection<Registration> Registrations { get; set; }
    }
}
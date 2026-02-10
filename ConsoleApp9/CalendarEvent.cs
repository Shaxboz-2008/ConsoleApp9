using System;

namespace ConsoleApp9
{
    public class CalendarEvent
    {
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public int DurationMinutes { get; set; }

        public CalendarEvent(string name, DateTime date, int duration)
        {
            EventName = name;
            EventDate = date;
            DurationMinutes = duration;
        }

        public bool IsToday
        {
            get { return EventDate.Date == DateTime.Now.Date; }
        }

        public TimeSpan? TimeUntilEvent
        {
            get
            {
                if (EventDate > DateTime.Now)
                    return EventDate - DateTime.Now;
                return null;
            }
        }
    }

}

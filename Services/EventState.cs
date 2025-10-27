using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace evantTaskMangemant.Services
{
    public class EventState
    {
        public List<EventData> Events { get; private set; } = new();
        public void AddEvent(EventData newEvent)
        {
            Events.Add(newEvent);
        }
         public EventData? GetEventByName(string name) //method to get event by name
        {
            return Events.FirstOrDefault(e =>
                e.EventName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }

    public class EventData
    {
        [Required(ErrorMessage = "please enter event name")]
        public string EventName { get; set; }

        [Required(ErrorMessage = "please enter event date")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "please enter location")]
        public string Location { get; set; }
    
         public List<string> RegisteredUsers { get; set; } = new();
    }
}
        
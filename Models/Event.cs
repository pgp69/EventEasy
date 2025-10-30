using System.ComponentModel.DataAnnotations;

namespace EventEasy.Models
{
    // Models/Event.cs
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }


}

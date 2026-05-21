using System.ComponentModel.DataAnnotations;

namespace CLDV6211POE.Models
{
	public class Venue
	{
		public int VenueId { get; set; }

		[Required(ErrorMessage = "Venue name is required")]
		[StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
		[Display(Name = "Venue Name")]
		public string Name { get; set; }

		[Required(ErrorMessage = "Location is required")]
		[StringLength(200)]
		public string Location { get; set; }

		[Range(1, 100000, ErrorMessage = "Capacity must be between 1 and 100,000")]
		public int Capacity { get; set; }

		[Display(Name = "Image URL")]
		public string? ImageUrl { get; set; }

		public ICollection<Event>? Events { get; set; }
	}
}
using System.ComponentModel.DataAnnotations;

namespace Kias_Kar_Kompany.Models
{
    public class Manufacturer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Manufacturer Name")]
        public string Manufacturer_Name { get; set; } = string.Empty;

        [Display(Name = "Manufacturer Country")]
        public string? Manufacturer_Country { get; set; }

        public List<Vehicle>? Vehicles { get; set; }
    }
}
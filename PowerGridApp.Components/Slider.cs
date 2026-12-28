using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace PowerGridApp.Components
{
    [Table("Slider")]
    public class Slider
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)] 
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public long Size { get; set; } // in bytes

        [NotMapped]
        [Required(ErrorMessage = "Please select an image file")]
        [DataType(DataType.Upload)] 
        public IFormFile? File { get; set; }
    }
}

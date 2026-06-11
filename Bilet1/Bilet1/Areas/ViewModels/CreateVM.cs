using System.ComponentModel.DataAnnotations;

namespace Bilet1.Areas.ViewModels
{
    public class CreateVM
    {
        public string? ImageURL { get; set; }
        [Required,MaxLength(30,ErrorMessage ="Kod uzundur")]
        public string Name { get; set; }
        [Required, MaxLength(30, ErrorMessage = "Kod uzundur")]
        public string TItle { get; set; }
      
        public IFormFile? imageFile  { get; set; }
    }
}

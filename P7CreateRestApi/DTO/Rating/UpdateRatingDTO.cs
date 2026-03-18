using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.DTO
{
    public class UpdateRatingDTO
    {
        [Required(ErrorMessage = "MoodysRating is required")]
        [StringLength(50, ErrorMessage = "MoodysRating cannot exceed 50 characters")]
        public string MoodysRating { get; set; } = string.Empty;

        [Required(ErrorMessage = "SandPRating is required")]
        [StringLength(50, ErrorMessage = "SandPRating cannot exceed 50 characters")]
        public string SandPRating { get; set; } = string.Empty;

        [Required(ErrorMessage = "FitchRating is required")]
        [StringLength(50, ErrorMessage = "FitchRating cannot exceed 50 characters")]
        public string FitchRating { get; set; } = string.Empty;

        [Required(ErrorMessage = "OrderNumber is required")]
        public byte? OrderNumber { get; set; }
    }
}
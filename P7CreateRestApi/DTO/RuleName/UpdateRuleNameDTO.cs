using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.DTO
{
    public class UpdateRuleNameDTO
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        public string Json { get; set; } = string.Empty;
        public string Template { get; set; } = string.Empty;
        public string SqlStr { get; set; } = string.Empty;
        public string SqlPart { get; set; } = string.Empty;
    }
}
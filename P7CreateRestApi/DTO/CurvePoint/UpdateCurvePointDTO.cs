using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.DTO
{
    public class UpdateCurvePointDTO
    {
        [Required(ErrorMessage = "CurveId is required")]
        public byte? CurveId { get; set; }

        [Required(ErrorMessage = "AsOfDate is required")]
        public DateTime? AsOfDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Term must be positive")]
        public double? Term { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "CurvePointValue must be positive")]
        public double? CurvePointValue { get; set; }
    }
}
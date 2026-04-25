using System.ComponentModel.DataAnnotations;

namespace ProductService.Service.DTOs;

public class UpdateStatusRequest
{
    [Required]
    [RegularExpression("^(AVAILABLE|SOLD|BOOKED)$",
        ErrorMessage = "Status must be one of: AVAILABLE, SOLD, BOOKED.")]
    public string Status { get; set; } = string.Empty;
}

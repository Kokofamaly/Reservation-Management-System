using System.ComponentModel.DataAnnotations;

namespace Dto;

public class RegisterDto
{
    [Required]
    [Length(3, 20)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MinLength(5)]
    public string Password { get; set; } = string.Empty;
}
using System.ComponentModel.DataAnnotations;

namespace Dto;

public class LoginDto
{
    [Required]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    [MinLength(5)]
    public string Password { get; set; } = string.Empty;
}
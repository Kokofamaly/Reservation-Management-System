using System.ComponentModel.DataAnnotations;

namespace Dto;

public class UpdateRoomDto
{
    [Required]
    public int Id { get; set; }
    [Required]
    [Length(3, 100)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    [Required]
    [MinLength(3)]
    public string Location { get; set; } = string.Empty;
    [Required]
    public bool IsActive { get; set; }
}
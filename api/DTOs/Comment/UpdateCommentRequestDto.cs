using System.ComponentModel.DataAnnotations;

namespace api.DTOs.Comment;

public class UpdateCommentRequestDto
{
    [Required]
    [MinLength(5,ErrorMessage = "At least 5 characters")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MinLength(5,ErrorMessage = "At least 5 characters")]
    [MaxLength(200)]
    public string Content { get; set; } = string.Empty;
    
}
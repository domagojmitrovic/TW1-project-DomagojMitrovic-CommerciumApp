using api.DTOs.Comment;
using api.Models;

namespace api.Mappers;

public static class CommentMapper
{
    public static Comment ToCommentFromUpdate(this UpdateCommentRequestDto commentDto)
    {
        return new Comment
        {
            Content = commentDto.Content,
            Title = commentDto.Title
        };
    }

    
    public static CommentDto ToCommentDto(this Comment comment)
    {
        return new CommentDto
        {

            Id = comment.Id,
            Title = comment.Title,
            Content = comment.Content,
            CreateOn = comment.CreateOn,
            StockId=comment.StockId
        };
    }  
    public static Comment ToCommentFromCreateCommentDto(this CreateCommentDto commentDto,int stockId)
    {
        return new Comment
        {
            Title = commentDto.Title,
            Content = commentDto.Content,
            StockId=stockId
        };
    }
}
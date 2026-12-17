using api.DTOs.Comment;
using api.Helpers;
using api.Models;

namespace api.Interfaces;

public interface ICommentRepository
{
    public  Task<List<Comment>> GetCommentsAsync();
    public Task<Comment?> GetByIdAsync(int id);
    public Task<Comment?> UpdateAsync(int id, Comment comment);
    public Task<Comment> CreateCommentAsync(Comment comment);
    public Task<Comment?> DeleteCommentAsync(int id);

}
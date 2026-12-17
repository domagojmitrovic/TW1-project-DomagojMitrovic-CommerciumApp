using api.Data;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class CommentRepository : ICommentRepository
{
    private readonly ApplicationDbContext _context;

    public CommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<Comment>> GetCommentsAsync()
    {
        return await _context.Comments.ToListAsync();
    }

    public async Task<Comment?> GetByIdAsync(int id)
    {
        return await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
        
    }

  

    public async Task<Comment?> UpdateAsync(int id, Comment comment)
    {
        var existingComment = await _context.Comments.FindAsync(id);
        if (existingComment == null)
        {
            return null;
        }

        existingComment.Title = comment.Title;
        existingComment.Content = comment.Content;
        await _context.SaveChangesAsync();
        return existingComment;
    }

    public async Task<Comment> CreateCommentAsync(Comment comment)
    {
         await _context.Comments.AddAsync(comment);
         await _context.SaveChangesAsync();
         return comment;
    }

    public async Task<Comment?> DeleteCommentAsync(int id)
    {
        var commentForDelete= await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
        if (commentForDelete == null)
        {
            return null;
        }

        _context.Comments.Remove(commentForDelete);
        await _context.SaveChangesAsync();
        return commentForDelete;
    }
}
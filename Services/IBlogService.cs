using Lab7.Models;

namespace Lab7.Services;

public interface IBlogService
{
    IEnumerable<Post> GetAllPosts();
    Post? GetPostById(int id);
    IEnumerable<Comment> GetCommentsByPostId(int postId);
    Comment? AddCommentToPost(int postId, Comment comment);
}

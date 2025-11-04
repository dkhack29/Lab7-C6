using Lab7.Models;
using System.Collections.Concurrent;

namespace Lab7.Services;

public class BlogService : IBlogService
{
    private readonly ConcurrentDictionary<int, Post> _posts = new();
    private int _nextPostId = 1;
    private int _nextCommentId = 1;

    public BlogService()
    {
        var samplePost = new Post
        {
            Id = _nextPostId++,
            Title = "Apollo Intensa Emozione (IE) - Siêu phẩm hiếm hoi của thế giới",
            Content = "Apollo Intensa Emozione (IE) là một trong những siêu phẩm hiếm hoi mang lại trải nghiệm lái thuần khiết giữa kỷ nguyên công nghệ.\n\nChỉ 10 chiếc được sản xuất trên toàn thế giới, mỗi chiếc là một tác phẩm nghệ thuật cơ khí – sở hữu động cơ V12 6.3L hút khí tự nhiên, công suất hơn 780 mã lực cùng thân vỏ carbon siêu nhẹ.\n\nThiết kế của IE là sự kết hợp hoàn hảo giữa công nghệ và cảm xúc. Những đường cắt mạnh mẽ, đuôi xe khí động học và ống xả ba họng mang lại vẻ đẹp cực kỳ khác biệt. Mỗi khi khởi động, tiếng gầm của động cơ V12 vang lên như một bản giao hưởng, khiến trái tim người yêu xe phải rung động.\n\nApollo IE không dành cho số đông – nó dành cho những người thực sự đam mê tốc độ và cảm giác lái nguyên bản, nơi mỗi cú nhấn ga là một khoảnh khắc bùng nổ cảm xúc.\n\nNếu có cơ hội, được cầm lái Apollo IE một lần chắc chắn sẽ là trải nghiệm khó quên trong đời — không chỉ vì sức mạnh, mà vì nó khiến người lái cảm nhận được \"linh hồn\" của tốc độ.",
            Comments = new List<Comment>
            {
                new Comment
                {
                    Id = _nextCommentId++,
                    Author = "Thanh",
                    Text = "Bài viết rất hay! Apollo IE thực sự là một kiệt tác. Động cơ V12 6.3L với hơn 780 mã lực chắc chắn sẽ mang lại trải nghiệm lái cực kỳ ấn tượng. Mơ ước được một lần ngồi sau vô lăng chiếc siêu xe này."
                },
                new Comment
                {
                    Id = _nextCommentId++,
                    Author = "Hóa",
                    Text = "Chỉ 10 chiếc được sản xuất trên toàn thế giới! Apollo IE thực sự là một siêu phẩm hiếm hoi. Thiết kế khí động học và tiếng gầm của động cơ V12 chắc chắn sẽ khiến bất kỳ ai yêu xe đều phải thán phục. Cảm ơn bạn đã chia sẻ bài viết tuyệt vời này!"
                }
            }
        };

        _posts.TryAdd(samplePost.Id, samplePost);
    }

    public IEnumerable<Post> GetAllPosts()
    {
        return _posts.Values.OrderBy(p => p.Id);
    }

    public Post? GetPostById(int id)
    {
        _posts.TryGetValue(id, out var post);
        return post;
    }

    public IEnumerable<Comment> GetCommentsByPostId(int postId)
    {
        var post = GetPostById(postId);
        return post?.Comments ?? Enumerable.Empty<Comment>();
    }

    public Comment? AddCommentToPost(int postId, Comment comment)
    {
        var post = GetPostById(postId);
        if (post == null)
        {
            return null;
        }

        comment.Id = Interlocked.Increment(ref _nextCommentId);
        post.Comments.Add(comment);
        return comment;
    }
}

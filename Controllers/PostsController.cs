using Lab7.Models;
using Lab7.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab7.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PostsController : ControllerBase
{
    private readonly IBlogService _blogService;
    private readonly ILogger<PostsController> _logger;

    public PostsController(IBlogService blogService, ILogger<PostsController> logger)
    {
        _blogService = blogService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Post>), StatusCodes.Status200OK)]
    public IActionResult GetAllPosts()
    {
        try
        {
            var posts = _blogService.GetAllPosts();
            return Ok(posts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving posts");
            return StatusCode(500, "An error occurred while retrieving posts.");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Post), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetPost(int id)
    {
        try
        {
            var post = _blogService.GetPostById(id);
            if (post == null)
            {
                return NotFound($"Post with ID {id} not found.");
            }

            return Ok(post);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving post with ID {PostId}", id);
            return StatusCode(500, "An error occurred while retrieving the post.");
        }
    }

    [HttpGet("{id}/comments")]
    [ProducesResponseType(typeof(IEnumerable<Comment>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetComments(int id)
    {
        try
        {
            var post = _blogService.GetPostById(id);
            if (post == null)
            {
                return NotFound($"Post with ID {id} not found.");
            }

            var comments = _blogService.GetCommentsByPostId(id);
            return Ok(comments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comments for post ID {PostId}", id);
            return StatusCode(500, "An error occurred while retrieving comments.");
        }
    }

    [HttpPost("{id}/comments")]
    [ProducesResponseType(typeof(Comment), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult AddComment(int id, [FromBody] Comment comment)
    {
        try
        {
            if (comment == null)
            {
                return BadRequest("Comment data is required.");
            }

            if (string.IsNullOrWhiteSpace(comment.Author))
            {
                return BadRequest("Author is required and cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(comment.Text))
            {
                return BadRequest("Text is required and cannot be empty.");
            }

            var post = _blogService.GetPostById(id);
            if (post == null)
            {
                return NotFound($"Post with ID {id} not found.");
            }

            var createdComment = _blogService.AddCommentToPost(id, comment);
            if (createdComment == null)
            {
                return NotFound($"Post with ID {id} not found.");
            }

            return CreatedAtAction(nameof(GetComments), new { id }, createdComment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding comment to post ID {PostId}", id);
            return StatusCode(500, "An error occurred while adding the comment.");
        }
    }
}

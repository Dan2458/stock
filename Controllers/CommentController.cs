using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using api.Dtos.Comment; 
using api.Interfaces;
using api.Mappers;      
using api.Models;       
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IStockRepository _stockRepo; 

        public CommentController(ICommentRepository commentRepo, IStockRepository stockRepo)
        {
            _commentRepo = commentRepo;
            _stockRepo = stockRepo;
        }
        
        // 1. GET ALL COMMENTS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var comments = await _commentRepo.GetAllAsync();
            var commentDto = comments.Select(s => s.ToCommentDto());
            
            return Ok(commentDto);
        }

        // 2. GET COMMENT BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var comment = await _commentRepo.GetByIdAsync(id);

            if (comment == null)
            {
                return NotFound("Comment not found.");
            }

            return Ok(comment.ToCommentDto());
        }

        // 3. SMART CREATE: ACCEPTS SINGLE COMMENT OR BULK COMMENTS FOR A STOCK
        [HttpPost("{stockId:int}")]
        public async Task<IActionResult> Create([FromRoute] int stockId, [FromBody] JsonElement jsonInput)
        {
            // Verify that the stock actually exists in the database first
            var stock = await _stockRepo.GetByIdAsync(stockId);
            if (stock == null)
            {
                return NotFound($"Cannot add comment. Stock with ID {stockId} does not exist.");
            }

            var listToProcess = new List<CommentDto>(); 
            bool isSingleObject = jsonInput.ValueKind == JsonValueKind.Object;

            // Case A: User sent an array/list [...]
            if (jsonInput.ValueKind == JsonValueKind.Array)
            {
                try
                {
                    var dtos = JsonSerializer.Deserialize<List<CommentDto>>(jsonInput.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (dtos != null) listToProcess.AddRange(dtos);
                }
                catch
                {
                    return BadRequest("Invalid JSON format inside the comment list.");
                }
            }
            // Case B: User sent a single object {...}
            else if (isSingleObject)
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<CommentDto>(jsonInput.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (dto != null) listToProcess.Add(dto);
                }
                catch
                {
                    return BadRequest("Invalid JSON comment structure.");
                }
            }
            else
            {
                return BadRequest("Payload must be a single JSON object or a valid JSON list.");
            }

            if (!listToProcess.Any())
            {
                return BadRequest("No comment data found in the request body.");
            }

            var createdComments = new List<Comment>();

            // Process and save all validated comments
            foreach (var dto in listToProcess)
            {
                // Mapping inline directly to resolve the ToCommentFromCreate error completely
                var commentModel = new Comment
                {
                    Title = dto.Title,
                    Content = dto.Content,
                    StockId = stockId
                };

                await _commentRepo.CreateAsync(commentModel);
                createdComments.Add(commentModel);
            }

            // Return 201 Created for a single comment entry
            if (isSingleObject && createdComments.Any())
            {
                var singleComment = createdComments.First();
                return CreatedAtAction(nameof(GetById), new { id = singleComment.Id }, singleComment.ToCommentDto());
            }

            // Return 200 OK for bulk entries
            return Ok(new { Message = $"Successfully attached {createdComments.Count} comments to Stock ID {stockId}.", Data = createdComments.Select(c => c.ToCommentDto()) });
        }
    }
}
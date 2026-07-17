using Bibliotek.Data;
using Bibliotek.DTOs;
using Bibliotek.DTOs;
using Bibliotek.Models;
using Bibliotek.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;
namespace Bibliotek.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ImageService _imageService;
        public BooksController(AppDbContext context, ImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }
       
        [HttpGet("AllBooks")]
        public async Task<ActionResult<List<BookDto>>> GetAllBooks()
        {
            var books = await _context.Books
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Publisher = b.Publisher,
                    Quantity = b.Quantity,
                    PublishTime = b.PublishTime,
                    ImageUrl = "https://localhost:7293/Images/Book/" + b.ImageUrl
                }).ToListAsync();

            return Ok(books);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<List<BookDto>>> GetBook(int id)
        {
            var book=await _context.Books.Where(b=>b.Id==id).Select(b=>new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Publisher = b.Publisher,
                Quantity = b.Quantity,
                PublishTime = b.PublishTime,
                ImageUrl = "https://localhost:7293/Images/Book/" + b.ImageUrl
            }).FirstOrDefaultAsync();
        
        
            return Ok(book);
        }


        [Authorize(Roles = "admin")]
        [HttpPost("AddBook")]
        public async Task<ActionResult<List<Book>>> Addbook([FromForm] CreateBookDto dto)
        {
            var fileName = await _imageService.SaveImage(dto.Image);
           
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Publisher = dto.Publisher,
                
                Quantity = dto.Quantity,
                PublishTime = dto.PublishTime,
                ImageUrl = fileName
            };
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
        _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }


        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromForm] UpdateBookDto dto)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound("Book is not found");
            if (dto.Image != null)
            {
                _imageService.DeleteImage(book.ImageUrl);
                book.ImageUrl = await _imageService.SaveImage(dto.Image);
            }

           

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.Publisher = dto.Publisher;
            book.Quantity = dto.Quantity;
            book.PublishTime = dto.PublishTime;
        
            

            await _context.SaveChangesAsync();

            return Ok(book);
        }


        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound("Book is not found");
            _imageService.DeleteImage(book.ImageUrl);
            _context.Remove(book);
            await _context.SaveChangesAsync();
            return Ok(book);



        }
    }
}

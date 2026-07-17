using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bibliotek.Models;
using Bibliotek.DTOs;
using Bibliotek.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Xml.Schema;
using Microsoft.VisualBasic;
namespace Bibliotek.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BorrowsController(AppDbContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpPost("BorrowBook")]
        public async Task<ActionResult> borrowbook(BorrowDto borrow)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                var userid = int.Parse(User.FindFirst("userId").Value);

                var book = await _context.Books.FindAsync(borrow.BookId);
                if (book == null)
                {
                    return NotFound("Book is Not Found");
                }
                var AvailableCount = book.Quantity - _context.Borrows
                  .Count(br => br.BookId == book.Id && !br.IsReturned);
                if (AvailableCount <= 0)
                    return BadRequest("All Copys Borrowed");



                var alreadyBorrowed = await _context.Borrows
        .AnyAsync(b =>
            b.BookId == book.Id &&
            b.UserId == userid &&
            !b.IsReturned);

                if (alreadyBorrowed)
                    return BadRequest("Already Borrowed");

                Borrow borow = new Borrow();
                borow.BookId = book.Id;
                borow.UserId = userid;
                borow.BorrowDate = DateTime.Now;
                borow.DueDate = DateTime.Now.AddDays(30);
                borow.IsReturned = false;
                _context.Borrows.Add(borow);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Ok("Books borrow done");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        [Authorize]
        [HttpPost("ReturnBook/{id}")]
        public async Task<IActionResult> returnbook(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var userid = int.Parse(User.FindFirst("userId").Value);
                var borrow = await _context.Borrows.FindAsync(id);
                if (borrow == null)
                {
                    return NotFound("Borrow Not Found");
                }
                if (borrow.IsReturned)
                {
                    return BadRequest("Alredy returned");
                }
                if (userid != borrow.UserId)
                    return Forbid("This Book is not Your");
                borrow.IsReturned = true;
                borrow.ReturDate = DateTime.Now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Books retuened");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }  
        [HttpGet("MyBorrows")]
        [Authorize]
        public async Task<ActionResult> getuserborrow()
        {
            var userid = int.Parse(User.FindFirst("userId").Value);
            var borrow = await _context.Borrows.Include(b => b.Book).Where(b => b.UserId == userid && b.IsReturned == false)
                .Select(b => new GetUserBorrowDto
                {Id=b.Id,
                    BookTitle = b.Book.Title,
                    BorrowDate = b.BorrowDate,
                    DueDate = b.DueDate,
                    DaysLeft = (b.DueDate - DateTime.Now).Days

                }).ToListAsync();
            return Ok(borrow);
        }
        [Authorize(Roles="admin")]
        [HttpGet("AllBorrows")]
public async Task<ActionResult> getallborrow()
        {
            var borrow=await _context.Borrows.Include(b=>b.Book).Include(b=>b.User).Where(b=>b.IsReturned== false)
                .Select(b=>new GetAllBorrowDto
                {
                BookTitle=b.Book.Title, 
                FirstName=b.User.FirstName,
                LastName=b.User.LastName,
                BorrowDate=b.BorrowDate,
                DaysLeft=(b.DueDate-DateTime.Now).Days 
             
                }).ToListAsync();
            return Ok(borrow);
        }
        [Authorize]
        [HttpGet("BookStatus")]

        public async Task<ActionResult> getbookstatus()
        {
            var books = await _context.Books
     .Select(b => new Bookstatus
     {
         Id = b.Id,
         Title = b.Title,
         Author = b.Author,
         Publisher = b.Publisher,
         Quantity = b.Quantity,

         BorrowedCount = _context.Borrows
             .Count(br => br.BookId == b.Id && !br.IsReturned),

         AvailableCount =(b.Quantity - _context.Borrows
             .Count(br => br.BookId == b.Id && !br.IsReturned))<0?0: b.Quantity - _context.Borrows
             .Count(br => br.BookId == b.Id && !br.IsReturned),

         IsAvailable = (b.Quantity - _context.Borrows
            .Count(br => br.BookId == b.Id && !br.IsReturned)) > 0?true:false
     })
     .ToListAsync();
            return Ok(books);
        }
    }
    }
    

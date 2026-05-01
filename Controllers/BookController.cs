using LibraryManagementSystem.Dto;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {

        private readonly IBookService _service;

        public BookController(IBookService service)
        {
            _service = service;
        }


        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddBook([FromForm] AddBookDto dto)
        {
            var result = await _service.AddBook(dto);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            return Ok(_service.GetBooks());
        }


        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBook(UpdateBookDto dto)
        {
            var result = await _service.UpdateBook(dto);
            return Ok(result);
        }

        [HttpPost("delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBook(DeleteBookDto dto)
        {
            var result = await _service.DeleteBook(dto);
            return Ok(result);
        }
    }
}

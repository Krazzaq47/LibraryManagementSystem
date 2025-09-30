using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly ILibrary _library;

        public LibraryController(ILibrary library)
        {
            _library = library;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var getAllLibraryBranches = await _library.GetAllAsync();
            return Ok(getAllLibraryBranches);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var library = await _library.GetByIdAsync(id);
            if (library == null) return NotFound();
            return Ok(library);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLibraryRequest request)
        {
            var library = await _library.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = library.LibraryId}, library);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateLibraryRequest request)
        {
            if (id != request.LibraryId) return BadRequest();
            var library = await _library.UpdateAsync(request);
            if (library == null) return NotFound();
            return Ok(library);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _library.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}

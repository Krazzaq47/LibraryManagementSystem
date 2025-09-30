using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using LibraryManagementSystem.DTOs.Requests;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class MembersController : ControllerBase
    {
        private readonly IMembers _members;

        public MembersController(IMembers members)
        {
            _members = members;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var getAllMembers = await _members.GetAllAsync();
            return Ok(getAllMembers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _members.GetByIdAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembersRequest request)
        {
            var member = await _members.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = member.MemberId}, member);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateMembersRequest request)
        {
            if (id != request.MemberId) return BadRequest();
            var member = await _members.UpdateAsync(request);
            if (member == null) return NotFound();
            return Ok(member);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _members.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}

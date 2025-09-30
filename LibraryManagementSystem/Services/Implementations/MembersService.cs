using System;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.DTOs.Response;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Implementations
{
    public class MembersService : IMembers
    {
        private readonly LibraryDBContext _libraryDBContext;

        public MembersService(LibraryDBContext libraryDBContext)
        {
           _libraryDBContext = libraryDBContext;
        }
        public async Task<MembersResponse> CreateAsync(CreateMembersRequest request)
        {
            var members = new Members
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                LibraryId = request.LibraryId,
                CellNumber = request.CellNumber,
                Address = request.Address,
                MembershipDate = request.MembershipDate,
                IsActive = request.IsActive,
            };
            _libraryDBContext.Members.Add(members);
           
            await _libraryDBContext.SaveChangesAsync();

            return await GetByIdAsync(members.MemberId);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var members = await _libraryDBContext.Members.FindAsync(id);
            if (members == null) return false;

            _libraryDBContext.Members.Remove(members);
            await _libraryDBContext.SaveChangesAsync();
            return true;
        }
         
        public async Task<IEnumerable<MembersResponse>> GetAllAsync()
        {
            return await _libraryDBContext.Members 
               .Select(u => new MembersResponse
               {
                   MemberId = u.MemberId,
                   FirstName = u.FirstName,
                   LastName = u.LastName,
                   Email = u.Email,
                   CellNumber = u.CellNumber,
                   Address = u.Address,
                   MembershipDate = u.MembershipDate,
                   IsActive = u.IsActive,
                   LibraryId=u.LibraryId
               })
               .ToListAsync();
        }

        public async Task<MembersResponse> GetByIdAsync(int id)
        {
            var u = await _libraryDBContext.Members 
                 .FirstOrDefaultAsync(x => x.MemberId == id);

            if (u == null) return null;

            return new MembersResponse
            {
                MemberId = u.MemberId,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                CellNumber = u.CellNumber,
                Address = u.Address,
                MembershipDate = u.MembershipDate,
                IsActive = u.IsActive,
                LibraryId=u.LibraryId
            };
        }

        public async Task<MembersResponse> UpdateAsync(UpdateMembersRequest request)
        {
            var member = await _libraryDBContext.Members.FindAsync(request.MemberId);
            if (member == null) return null;

            member.FirstName = request.FirstName;
            member.LastName = request.LastName;
            member.Email = request.Email;

            member.CellNumber = request.CellNumber;
            member.Address = request.Address;
            member.MembershipDate = request.MembershipDate;
            member.IsActive = request.IsActive;

            member.LibraryId = request.LibraryId;
            _libraryDBContext.Members.Update(member);
            await _libraryDBContext.SaveChangesAsync();

            return await GetByIdAsync(member.MemberId);
        }
    }
}

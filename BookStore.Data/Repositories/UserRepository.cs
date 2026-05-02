using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace BookStore.Data.Repositories
{
    public class UserRepository : IRepository<User>
    {
        private AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<User?> Create(User entity)
        {
            var user = await _context.Users.AddAsync(entity);
            await _context.SaveChangesAsync();
            return user.Entity;
        }
        public async Task Delete(int id)
        {
            var user = await GetById(id);
            if (user == null)
                return;
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        public async Task<List<User>> GetAll()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<User?> GetById(int id)
        {
            return await _context.Users.FindAsync(id);
        }
        public async Task<User?> Update(User entity)
        {
            var user = await GetById(entity.Id);
            if (user == null)
                return null;
            user = _context.Users.Update(entity).Entity;
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<List<User>> GetByName(string name, string lastName)
        {
            return await _context.Users.Where(u => u.Name.Contains(name) && u.LastName.Contains(lastName)).ToListAsync();
        }
    }
}
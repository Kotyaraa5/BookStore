using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Data.Repositories
{
    public class AuthorRepository : IRepository<Author>
    {
        private AppDbContext _context;
        public AuthorRepository(AppDbContext context) 
        { 
            _context = context;
        }
        public async Task<Author?> Create(Author entity)
        {
            var author = await _context.Authors.AddAsync(entity);
            await _context.SaveChangesAsync();
            return author.Entity;
        }
        public async Task Delete(int id)
        {
            var author = await GetById(id);
            if (author == null)
                return;
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Author>> GetAll()
        {
            return await _context.Authors.ToListAsync();
        }
        public async Task<Author?> GetById(int id)
        {
            return await _context.Authors.FindAsync(id);
        }
        public async Task<Author?> Update(Author entity)
        {
            var author = await GetById(entity.Id);
            if (author == null)
                return null;
            author = _context.Authors.Update(entity).Entity;
            await _context.SaveChangesAsync();
            return author;
        }
        public async Task<List<Author>> GetByName(string name)
        {
            return await _context.Authors.Where(a => a.FullName.Contains(name)).ToListAsync();
        }
    }
}

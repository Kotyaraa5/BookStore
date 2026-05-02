using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
namespace BookStore.Data.Repositories
{
    public class BookRepository : IRepository<Book>
    {
        private AppDbContext _context;
        public BookRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Book?> Create(Book entity)
        {
            var book = await _context.Books.AddAsync(entity);
            await _context.SaveChangesAsync();
            return book.Entity;
        }
        public async Task Delete(int id)
        {
            var book = await GetById(id);
            if (book == null)
                return;
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Book>> GetAll()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<Book?> GetById(int id)
        {
            return await _context.Books.FindAsync(id);
        }
        public async Task<Book?> Update(Book entity)
        {
            var book = await GetById(entity.Id);
            if (book == null)
                return null;
            book = _context.Books.Update(entity).Entity;
            await _context.SaveChangesAsync();
            return book;
        }
        public async Task<List<Book>> GetByTitle(string title)
        {
            return await _context.Books.Where(b => b.Title.Contains(title)).ToListAsync();
        }
        public async Task<List<Book>> GetByGenre(string genre)
        {
            return await _context.Books.Where(b => b.Genres.Contains(genre)).ToListAsync();
        }
        public async Task<List<Book>> GetByPrice(decimal minPrice = 0, decimal maxPrice = decimal.MaxValue)
        {
            return await _context.Books.Where(b => b.Price >= minPrice &&  b.Price <= maxPrice).ToListAsync();
        }
    }
}
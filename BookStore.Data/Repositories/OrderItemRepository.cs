using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace BookStore.Data.Repositories
{
    public class OrderItemRepository : IRepository<OrderItem>
    {
        private AppDbContext _context;
        public OrderItemRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<OrderItem?> Create(OrderItem entity)
        {
            var orderItem = await _context.OrderItems.AddAsync(entity);
            await _context.SaveChangesAsync();
            return orderItem.Entity;
        }
        public async Task Delete(int id)
        {
            var orderItem = await GetById(id);
            if (orderItem == null)
                return;
            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();
        }
        public async Task<List<OrderItem>> GetAll()
        {
            return await _context.OrderItems.ToListAsync();
        }
        public async Task<OrderItem?> GetById(int id)
        {
            return await _context.OrderItems.FindAsync(id);
        }
        public async Task<OrderItem?> Update(OrderItem entity)
        {
            var orderItem = await GetById(entity.Id);
            if (orderItem == null)
                return null;
            orderItem = _context.OrderItems.Update(entity).Entity;
            await _context.SaveChangesAsync();
            return orderItem;
        }
    }
}
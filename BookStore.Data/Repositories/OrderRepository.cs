using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace BookStore.Data.Repositories
{
    public class OrderRepository : IRepository<Order>
    {
        private AppDbContext _context;
        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Order?> Create(Order entity)
        {
            var order = await _context.Orders.AddAsync(entity);
            await _context.SaveChangesAsync();
            return order.Entity;
        }
        public async Task Delete(int id)
        {
            var order = await GetById(id);
            if (order == null)
                return;
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Order>> GetAll()
        {
            return await _context.Orders.ToListAsync();
        }
        public async Task<Order?> GetById(int id)
        {
            return await _context.Orders.FindAsync(id);
        }
        public async Task<Order?> Update(Order entity)
        {
            var order = await GetById(entity.Id);
            if (order == null)
                return null;
            order = _context.Orders.Update(entity).Entity;
            await _context.SaveChangesAsync();
            return order;
        }
    }
}
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using OrderApi.Application.Interface;
using OrderApi.Domain.Entities;
using OrderApi.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OrderApi.Infrastructure.Repository
{
    public class OrderRepository(OrderDbContext context) : IOrder
    {
        public async Task<Response> CreateAsync(Order entity)
        {
            try
            {
                var order=context.Orders.Add(entity).Entity;
                await context.SaveChangesAsync();
                return order.Id > 0 ? new Response(true, "Order Created Successfully") : new Response(false, "problem while Creating order");


            }

            catch (Exception ex) { 
            
               LogException.LogExceptions(ex);

                return new Response(false, "Error occured during Creating Order");
            
            }
        }

        public async Task<Response> DeleteAsync(Order entity)
        {
            try
            {
                var order = await FindByIdAsync(entity.Id);

                if(order is null)
                {
                    return new Response(false, "Not Found");
                }

                context.Orders.Remove(order);
                await context.SaveChangesAsync();
                return new Response(true, "Order Deleted Successfully");
            }

            catch (Exception ex)
            {

                LogException.LogExceptions(ex);

                return new Response(false, "Error occured during Creating Order");

            }
        }

        public async Task<Order> FindByIdAsync(int id)
        {
            try
            {
                var order = await context.Orders.FirstOrDefaultAsync(x => x.Id == id);

                return order is not null? order : null!;
            }

            catch (Exception ex)
            {

                LogException.LogExceptions(ex);

                throw new Exception("Error");

            }
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            try
            {
                var orders = await context.Orders.AsNoTracking().ToListAsync();

                return orders is not null ? orders : null!;
            }

            catch (Exception ex)
            {

                LogException.LogExceptions(ex);

                throw new Exception("Error");

            }
        }

        public async Task<Order> GetByAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {

                var order=await context.Orders.Where(predicate).FirstOrDefaultAsync();

                return order is not null ? order : null!;
            }

            catch (Exception ex)
            {

                LogException.LogExceptions(ex);

               throw new Exception("Error occured during Creating Order");

            }
        }

        public async Task<IEnumerable<Order>> GetOrderAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {

                var order = await context.Orders.Where(predicate).ToListAsync();

                return order is not null ? order : null!;
            }

            catch (Exception ex)
            {

                LogException.LogExceptions(ex);

                throw new Exception("Error occured during Creating Order");

            }
        }

        public async Task<Response> UpdateAsync(Order entity)
        {
            try
            {

                var order=await FindByIdAsync(entity.Id);

                if (order is null) return new Response(false, "Order Not Found");

                context.Entry(order).CurrentValues.SetValues(entity);
                await context.SaveChangesAsync();

                return new Response(true, $"Order {entity.Id} updated successfully!");

            }

            catch (Exception ex)
            {

                LogException.LogExceptions(ex);

                return new Response(false, "Error occured during Creating Order");

            }
        }
    }
}

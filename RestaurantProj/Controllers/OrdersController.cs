
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantProj.Models;

namespace RestaurantProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly RestaurantContext _context;
        private readonly UserManager<User> _userManager;

        public OrdersController(RestaurantContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        
        // GET: api/Orders

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ToListAsync();

            // Map the Order entities to OrderDto objects
            var orderDtos = orders.Select(order => new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TableId = order.TableId
            }).ToList();

            return Ok(orderDtos);
        }

        [HttpGet("OrderDetails")]
        public async Task<ActionResult<IEnumerable<OrderDetail>>> GetOrderDetails()
        {
            var orders = await _context.OrderDetails
                .ToListAsync();


            return Ok(orders);
        }


        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        
        [HttpGet("table/{tableId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByTableId(int tableId)
        {
            var orders = await _context.Orders
                .Where(o => o.TableId == tableId) // Filter by the given tableId
                .Include(o => o.OrderDetails)
                .ToListAsync();

            if (orders.Count == 0)
            {
                return NotFound($"No orders found for TableId: {tableId}");
            }

            // Map the Order entities to OrderDto objects
            var orderDtos = orders.Select(order => new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TableId = order.TableId
            }).ToList();

            return Ok(orderDtos);
        }

        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(CreateOrderDto orderData)
        {
            // var currentUser = await _userManager.GetUserAsync(HttpContext.User);

            // if (currentUser == null || currentUser.Role == UserRole.Admin)
            // {
            //     return Unauthorized();
            // }
            if (!Enum.IsDefined(typeof(Status), orderData.Status))
            {
                return BadRequest("Invalid status.");
            }

            // Check if the order status is valid
            var details = orderData.OrderDetails.Select(od => //new OrderDetail
            {
               // Check if the product status is valid
            if (!Enum.IsDefined(typeof(Status), od.ProductStatus))
            {
                return new OrderDetail
                {
                    Price = od.Price,
                    Quantity = od.Quantity,
                    ProductId = od.ProductId,
                    ProductStatus = Status.PREPARING
                };
            }

            return new OrderDetail
            {
                Price = od.Price,
                Quantity = od.Quantity,
                ProductId = od.ProductId,
                ProductStatus = od.ProductStatus
            };
        }).ToList();

            var order = new Order
            {
                OrderDate = DateTime.Now,
                Status = orderData.Status,
                TableId = orderData.TableId,
                OrderDetails = details
                
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, [FromBody] CreateOrderDto orderDto)
        {
            if (id != orderDto.Id)
            {
                return BadRequest();
            }

            var existingOrder = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (existingOrder == null)
            {
                return NotFound();
            }

            // Check if the new order status is valid
            if (!Enum.IsDefined(typeof(Status), orderDto.Status))
            {
                return BadRequest("Invalid order status.");
            }

            // Update order properties
            existingOrder.TableId = orderDto.TableId; 
            existingOrder.Status = orderDto.Status;
           
            var existingDetails = existingOrder.OrderDetails;
            // Update order details
            existingOrder.OrderDetails.Clear();
            existingOrder.OrderDetails.AddRange(orderDto.OrderDetails.Select(od =>
            {
                var odExist = existingDetails.Find(x => x.Id == od.Id);

                if (odExist != null)
                {
                    odExist.Price = od.Price;
                    odExist.Quantity = od.Quantity;
                    
                    return odExist;
                }
                //-------

                //var orderDetailsDto = existingDetails.GetRange(ProductStatus, 4);
                //// Check if the new order status is valid
                //if (!Enum.IsDefined(typeof(ProductStatus), ProductStatus))
                //{
                //    return BadRequest("Invalid order status.");
                //}

                // Check if the product status is valid. if not valid, sets it to default.
                if (!Enum.IsDefined(typeof(Status), od.ProductStatus))
                {
                    return new OrderDetail
                    {
                        Id = 0,
                        ProductId = od.ProductId,
                        Quantity = od.Quantity,
                        Price = od.Price,
                        ProductStatus = Status.PREPARING
                    };
                }

                return new OrderDetail
                {
                    Id = 0,
                    ProductId = od.ProductId,
                    Quantity = od.Quantity,
                    Price = od.Price,
                    ProductStatus = od.ProductStatus
                };

            }));

            _context.Orders.Update(existingOrder);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }


        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // Check if the order has any associated order items
            var orderItems = await _context.OrderDetails.Where(o => o.Id == order.Id).ToListAsync();
            if (orderItems.Any())
            {
                // Delete the order items first
                foreach (var orderItem in orderItems)
                {
                    _context.OrderDetails.Remove(orderItem);
                }

                // Save the changes to the order items
                await _context.SaveChangesAsync();
            }

            // Then delete the order
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}


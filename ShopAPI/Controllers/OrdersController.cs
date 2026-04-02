using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAPI.Data;
using ShopAPI.Models;

namespace ShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/orders
        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _context.Orders.Include(o => o.OrderItems).ToList();
            return Ok(orders);
        }

        // GET: api/orders/5
        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound();
            return Ok(order);
        }

        // POST: api/orders
        [HttpPost]
        public IActionResult CreateOrder([FromBody] string customerName)
        {
            var order = new Order
            {
                CustomerName = customerName,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            _context.Orders.Add(order);
            _context.SaveChanges();
            return Ok(order);
        }

        // POST: api/orders/5/items
        [HttpPost("{orderId}/items")]
        public IActionResult AddItemToOrder(int orderId, [FromBody] AddItemRequest request)
        {
            var order = _context.Orders.Find(orderId);
            if (order == null)
                return NotFound("Order not found");

            var product = _context.Products.Find(request.ProductId);
            if (product == null)
                return NotFound("Product not found");

            var orderItem = new OrderItem
            {
                OrderId = orderId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.Price
            };

            // Уменьшаем остаток
            product.Stock -= request.Quantity;

            _context.OrderItems.Add(orderItem);
            _context.SaveChanges();

            return Ok(orderItem);
        }

        // PUT: api/orders/5/status
        [HttpPut("{id}/status")]
        public IActionResult UpdateOrderStatus(int id, [FromBody] OrderStatus status)
        {
            var order = _context.Orders.Find(id);
            if (order == null)
                return NotFound();

            order.Status = status;
            _context.SaveChanges();
            return Ok(order);
        }
    }

    // Вспомогательный класс для добавления товара в заказ
    public class AddItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
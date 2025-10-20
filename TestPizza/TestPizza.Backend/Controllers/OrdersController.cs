using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestPizza.Backend.Data;
using TestPizza.Backend.DTO;
using TestPizza.Backend.Model;

namespace TestPizza.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly PizzaStoreContext _db;

        public OrdersController(PizzaStoreContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderWithStatus>>> GetOrders()
        {
            var orders = await _db.Orders
            .Include(o => o.Pizzas).ThenInclude(p => p.Special)
            .Include(o => o.Pizzas).ThenInclude(p => p.Toppings).ThenInclude(t => t.Topping)
            .OrderByDescending(o => o.CreatedTime)
            .ToListAsync();

            return orders.Select(o => OrderWithStatus.FromOrder(o)).ToList();
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponse>> PlaceOrder(OrderDTO orderDto)
        {
            var order = new Order
            {
                CreatedTime = DateTime.Now,
                UserId = "default-user", // or get from authentication
                DeliveryAddress = orderDto.DeliveryAddress,
                Pizzas = new List<Pizza>()
            };

            foreach (var pizzaDto in orderDto.Pizzas)
            {
                var pizza = new Pizza
                {
                    SpecialId = pizzaDto.SpecialId,
                    Size = pizzaDto.Size,
                    Toppings = new List<PizzaTopping>()
                };

                foreach (var toppingId in pizzaDto.ToppingIds)
                {
                    pizza.Toppings.Add(new PizzaTopping
                    {
                        ToppingId = toppingId
                    });
                }

                order.Pizzas.Add(pizza);
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            return new OrderResponse { OrderId = order.OrderId };
        }
    }
}

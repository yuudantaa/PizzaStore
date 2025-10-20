using TestPizza.Backend.Model;

namespace TestPizza.Backend.DTO
{
    public class OrderDTO
    {
        public Address DeliveryAddress { get; set; } = new Address();
        public List<PizzaDTO> Pizzas { get; set; } = new List<PizzaDTO>();
    }
}

namespace TestPizza.Backend.DTO
{
    public class PizzaDTO
    {
        public int SpecialId { get; set; }
        public int Size { get; set; }
        public List<int> ToppingIds { get; set; } = new List<int>();
    }
}

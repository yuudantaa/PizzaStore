using TestPizza.Backend.Model;

namespace TestPizza.Backend.Data
{
    public interface ISpecials
    {
        Task<IEnumerable<PizzaSpecial>> GetSpecials();
    }
}

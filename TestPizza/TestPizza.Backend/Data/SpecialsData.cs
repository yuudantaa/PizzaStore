using Microsoft.EntityFrameworkCore;
using TestPizza.Backend.Model;

namespace TestPizza.Backend.Data
{
    public class SpecialsData : ISpecials
    {
        private readonly PizzaStoreContext _context;
        public SpecialsData(PizzaStoreContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<PizzaSpecial>> GetSpecials()
        {
            var specials = await _context.Specials.ToListAsync();
            return specials.OrderByDescending(s => s.BasePrice);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PetAdoptionSystem.Models;

namespace PetAdoptionSystem.Strategies
{
    public class AvailablePetsSearchDecorator : IPetSearchStrategy
    {
        private readonly IPetSearchStrategy searchStrategy;

        public AvailablePetsSearchDecorator(IPetSearchStrategy searchStrategy)
        {
            this.searchStrategy = searchStrategy;
        }

        public List<Pet> Search(List<Pet> pets, string searchTerm)
        {
            return searchStrategy.Search(pets, searchTerm)
                .Where(pet => !pet.IsAdopted)
                .ToList();
        }
    }
}
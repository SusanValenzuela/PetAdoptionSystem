using PetAdoptionSystem.Models;
using PetAdoptionSystem.Services;

PetService petService = new PetService();
PetCatalogFacade petCatalog = new PetCatalogFacade(petService);

petService.AddPet(new Pet
{
    Id = 1,
    Name = "Luna",
    Species = "Cat",
    Age = 2
});

petService.AddPet(new Pet
{
    Id = 3,
    Name = "Cleo",
    Species = "Cat",
    Age = 1,
    IsAdopted = false
});

petService.AddPet(new Pet
{
    Id = 4,
    Name = "Oliver",
    Species = "Cat",
    Age = 5,
    IsAdopted = true
});

Console.WriteLine("Pet Adoption Management System");
Console.WriteLine("------------------------------");

foreach (Pet pet in petService.GetAllPets())
{
    Console.WriteLine($"Name: {pet.Name}");
    Console.WriteLine($"Species: {pet.Species}");
    Console.WriteLine($"Age: {pet.Age}");
    Console.WriteLine($"Adopted: {pet.IsAdopted}\n");
}

Console.WriteLine("\nAll matching cats:");

foreach (Pet pet in petCatalog.SearchBySpecies("Cat"))
{
    Console.WriteLine($"{pet.Name} - {pet.Species}");
}

Console.WriteLine("\nAvailable cats:");

foreach (Pet pet in petCatalog.SearchAvailableBySpecies("Cat"))
{
    Console.WriteLine($"{pet.Name} - {pet.Species}");
}

Console.WriteLine("\nSearch results for Luna:");

foreach (Pet pet in petCatalog.SearchByName("Luna"))
{
    Console.WriteLine($"{pet.Name} - {pet.Species}");
}

petService.AddPet(new Pet
{
    Id = 2,
    Name = "Milo",
    Species = "Cat",
    Age = 3,
    IsAdopted = true
});

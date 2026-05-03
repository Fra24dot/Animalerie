using Animalerie.Models.Animals;
using Animalerie.Models.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Animalerie
{
    public class Animalerie
    {
        private List<Animal> _animals = new List<Animal>();

        //Add an Animal
        public void AddAnimal(Animal animal)
        {
            if (animal == null) return;
            _animals.Add(animal);

        }

        //Get 
        public IReadOnlyList<Animal> GetAnimals()
        { 
            return _animals.AsReadOnly(); 
        }

        //Number of cats
         public int CountCat()
         {
                return _animals.Count(c => c is Cat);
         }

        //Namber of dogs
        public int CountDog()
        {
            return _animals.Count(d => d is Dog);
        }

        //Namber of Birds
        public int CountBird()
        {
            return _animals.Count(b => b is Bird);
        }


        //Animals with details
        public void ToListAnimals()
        {
            foreach (Animal animal in _animals)
            {
                Console.WriteLine($"{animal.Name}, " +
                    $"{animal.GetType().Name}, {animal.Age} years old, " +
                    $"{animal.GetHumanAge()} years in human age");
            }
        }

        //Checking night deaths
        public void CheckNightDeaths()
        {
            Random random = new Random();
            foreach (Animal animal in _animals)
            {
                if (random.NextDouble() < animal.DeathProbability)
                {
                    Console.WriteLine($"{animal.Name} is dead during the night");
                }
            }
        }


    }
}

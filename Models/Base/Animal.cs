using Animalerie.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Animalerie.Models.Base
{
    public abstract class Animal
    {
        
        public string Name { get; private set; }

        public int Weight { get; private set; } 

        public int Height { get; private set; }

        public int Age { get; private set; } 
        
        public Gender Gender { get; private set; }

        public DateTime Arrival {  get; private set; }

        public abstract double DeathProbability { get; }

        public Animal (string name, int weight, int height, int age, Gender gender, DateTime arrival)
        {
            Name = name;
            Weight = weight;
            Height = height;
            Age = age;
            Gender = gender;
            Arrival = arrival;
        }

        public abstract void AnimalSound();


        public abstract int GetHumanAge();

        

    }
}

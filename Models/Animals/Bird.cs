using Animalerie.Models.Base;
using Animalerie.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Animalerie.Models.Animals
{
    public class Bird : Animal
    {
        public string Color { get; private set; }
        public bool NeedsAviary { get; private set; }

        public Bird(string name, int weight, int height, int age, Gender gender,
            DateTime arrival, string color, bool needsAviary) 
            : base(name, weight, height, age, gender, arrival)
        {
            Color = color;
            NeedsAviary = needsAviary;
        }

        public override double DeathProbability => 0.03;

        public override void AnimalSound()
        {
            Console.WriteLine("The birds goes chip chip");
        }

        public override int GetHumanAge()
        {
            return Age * 5;
        }
    }
}

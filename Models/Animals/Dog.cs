using Animalerie.Models.Base;
using Animalerie.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Animalerie.Models.Animals
{
    public class Dog : Animal
    {
        public string CollarColor { get; private set; }
        public bool IsTrained { get; private set; }
        public string Race {  get; private set; }

        public Dog(string name, int weight, int height, int age, Gender gender,
           DateTime arrival, string collarColor, bool isTrained, string race)
            : base(name, weight, height, age, gender, arrival)
        {
            CollarColor = collarColor;
            IsTrained = isTrained;
            Race = race;
            
        }
        public override double DeathProbability => 0.01;

        public override void AnimalSound()
        {
            Console.WriteLine("The dog goes woof");
        }

        public override int GetHumanAge()
        {
            return Age * 7;
        }
    }
}

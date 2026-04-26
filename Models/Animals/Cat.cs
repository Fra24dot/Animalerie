using Animalerie.Models.Base;
using Animalerie.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Animalerie.Models.Animals
{
    public class Cat : Animal
    {

        public string Personality { get; private set; }
        public bool HasClippedClaws { get; private set; }
        public bool HasLongHair { get; private set; }



        public Cat(string name, int weight, int height, int age, Gender gender,
           DateTime arrival, string personality, bool hasClippedClaws, bool hasLongHair)
        : base(name, weight, height, age, gender, arrival)
        {
            Personality = personality;
            HasClippedClaws = hasClippedClaws;
            HasLongHair = hasLongHair;
        }

        public override double DeathProbability => 0.005;

        public override void AnimalSound()
        {
            Console.WriteLine("The cat goes miaow");
        }

        public override int GetHumanAge()
        {
            return Age * 7;
        }
    }
}

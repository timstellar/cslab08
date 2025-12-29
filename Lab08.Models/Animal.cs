using System;
using System.Xml.Serialization;

namespace Lab08.Models
{
    public enum eClassificationAnimal { Herbivores, Carnivores, Omnivores }
    public enum eFavoriteFood { Meat, Plants, Everything }

    [XmlInclude(typeof(Cow))]
    [XmlInclude(typeof(Lion))]
    [XmlInclude(typeof(Pig))]
    public abstract class Animal
    {
        public string? Country { get; set; }
        public bool HideFromOtherAnimals { get; set; }
        public string? Name { get; set; }
        public string? WhatAnimal { get; set; }
        public eClassificationAnimal Classification { get; set; }

        public Animal() { }

        public void Deconstruct(out string? name, out eClassificationAnimal classification)
        {
            name = Name;
            classification = Classification;
        }

        public virtual eFavoriteFood GetFavouriteFood() => eFavoriteFood.Everything;
        public virtual string SayHello() => $"Hello, I'm {Name} the {WhatAnimal}";
        public string GetClassificationAnimal() => Classification.ToString();

        public override string ToString()
        {
            return $"{GetType().Name}: Name={Name}, WhatAnimal={WhatAnimal}, Country={Country}, Hide={HideFromOtherAnimals}, Classification={Classification}, Favourite={GetFavouriteFood()}";
        }
    }

    public class Cow : Animal
    {
        public Cow()
        {
            WhatAnimal = "Cow";
            Classification = eClassificationAnimal.Herbivores;
        }

        public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Plants;
        public override string SayHello() => "Moo!";
    }

    public class Lion : Animal
    {
        public Lion()
        {
            WhatAnimal = "Lion";
            Classification = eClassificationAnimal.Carnivores;
        }

        public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Meat;
        public override string SayHello() => "Roar!";
    }

    public class Pig : Animal
    {
        public Pig()
        {
            WhatAnimal = "Pig";
            Classification = eClassificationAnimal.Omnivores;
        }

        public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Everything;
        public override string SayHello() => "Oink!";
    }
}


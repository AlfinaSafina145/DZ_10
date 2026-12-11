using System;

namespace DZ_10.Classes
{
    internal class Person
    {
        public string Name;
        public string Hobby;
        public string Reaction;

        public Person(string name, string hobby, string reaction)
        {
            Name = name;
            Hobby = hobby;
            Reaction = reaction;
        }

        public override string ToString()
        {
            return $"{Name} увлекается: {Hobby}";
        }
    }
}
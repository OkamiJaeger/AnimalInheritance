using Microsoft.VisualBasic;
using System;
using System.Xml.Linq;

namespace Inheritance
{
    // base Class 
    class Animal
    {
        private string name; // only accessible within this class
        protected string type; //accessible from derived classes
        public string color;  // accessible from any class

        public void setName(string name)
        {
            this.name = name;
        }
        public virtual string getName()
        {
            return this.name;
        }
        public void setType(string type)
        {
            this.type = type;
        }
        public virtual string getType()
        {
            return this.type;
        }


        public void display()
        {
            Console.WriteLine($"Animal Information: \nName: {name} \nType: {type} \nColor: {color}\n");
        }
    }

    //derived class
    class Horse : Animal
    {
        public string breed;
        protected int age;
        private double speed;

        public void setAge(int age)
        {
            this.age = age;
        }
        public virtual int getAge()
        {
            return age;
        }

        public override string getName()
        {
            return base.getName();
        }
        public override string getType()
        {
            return type;
        }
        public virtual string sound()
        {
            return "Neighs a lot";
        }
        public virtual double setSpeed(double speed)
        {
            this.speed = speed;
            return this.speed;
        }

        public void display(string name)
        {
            Console.WriteLine($"Animal Information: \nName: {name} \nType: {type}, {breed} \nColor: {color} \nAge: {age} \nAverage Speed: {speed}\n");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            //Object of the base class Animal
            Animal mammal = new Animal();
            mammal.setName("Luna");
            mammal.setType("Wolf");
            mammal.color = "Gray";
            mammal.display();

            //Object of derived class Horse
            Horse GoldShip = new Horse();
            GoldShip.setName("Gold Ship");
            GoldShip.setType("Horse");
            GoldShip.color = "White";
            GoldShip.breed = "Thoroughbred";
            GoldShip.setAge(16);
            GoldShip.setSpeed(70);
            GoldShip.display(GoldShip.getName());

        }

    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication22
{
    class Program
    {
        static void Main(string[] args)
        {

            //staff s1 = new staff();
            //s1.displaystaff();
            //staff s2 = new staff();
            //s2.displaystaff();

            //phone s1 = new phone();
            //s1.displayphone();
            //phone s2 = new phone();
            //s2.displayphone();

            //fan s1 = new fan();
            //s1.displayfan();
            //fan s2 = new fan();
            //s2.displayfan();

            sleper s1 = new sleper();
            s1.displaysleper();
            sleper s2 = new sleper();
            s2.displaysleper();



        }
        public class staff
        {
            private string Name;
            private string Salary;
            private string Mobileno;

            public staff()
            {
                Name = "anu";
                Salary = "0";
                Mobileno = "1234567891";
            }
            public staff(string name, string salary, string mobileno)
            {
                this.Name = name;
                this.Salary = salary;
                this.Mobileno = mobileno;
            }
            public void displaystaff()
            {
                Console.WriteLine("name:" + this.Name + "salary:" + this.Salary + "mobileno:" + this.Mobileno);
            }
        }

        public class phone
        {
            private int prize;
            private string Colour;
            private string Model;


            public phone()
            {
                prize = 0;
                Colour = "blue";
                Model = "y20";
            }
            public phone(int prize, string colour, string model)
            {
                this.prize = prize;
                this.Colour = colour;
                this.Model = model;
            }
            public void displayphone()
            {
                Console.WriteLine("prize:" + this.prize + "colour:" + this.Colour + "model:" + this.Model);
            }

        }
        public class fan
        {
            private int prize;
            private string speed;
            private string Model;

            public fan()
            {
                prize=0;
                speed="high";
                Model="selling fan";
            }
            public fan(int prize, string speed, string model)
            {
                this.prize = prize;
                this.speed = speed;
                this.Model = model;
            }
            public void displayfan()
            {
                Console.WriteLine("prize:" + this.prize + "speed:" + this.speed + "model:" + this.Model);
            }
        }

        public class sleper
        {
            private int prize;
            private string quality;
            private int size;

            public sleper()
            {
                prize = 0;
                quality = "nice";
               size = 9;
            }
            public sleper(int prize, string quality, int size)
            {
                this.prize = prize;
                this.quality= quality;
                this.size = size;
            }
            public void displaysleper()
            {
                Console.WriteLine("prize:" + this.prize + "quality:" + this.quality + "size:" + this.size);
            }
        }





    }       
}

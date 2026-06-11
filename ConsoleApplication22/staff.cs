using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication22
{
    class staff
    {
        public string Name;
        public string salary;
        public string mobileno;

        public void displaystaff()
        {
            Console.WriteLine("name");
            Console.WriteLine("salary");
            Console.WriteLine("mobileno");
            Console.WriteLine("name:" + this.Name + "salary:" + this.salary + "mobileno:" + this.mobileno);
        }


        //public int prize;
        //public string Colour;
        //public string Model;

            //public void displayphone()
            //{
            //    Console.WriteLine("prize");
            //    Console.WriteLine("colour");
            //    Console.WriteLine("Model");
            //    Console.WriteLine("prize:" + this.prize + "colour:" + this.Colour + "model:" + this.Model);
            //}

            public int prize;
            public string speed;
            public string Model;

            public void displayfan()
            {
                Console.WriteLine("prize");
                Console.WriteLine("speed");
                Console.WriteLine("Model");
                Console.WriteLine("prize:" + this.prize + "speed:" + this.speed + "model:" + this.Model);
            }
    }
}

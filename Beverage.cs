using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_3._4
{

    //Abstract Base Beverage Class
    public abstract class Beverage
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Size { get; set; }
    }

    //Inherited Coffee Class
    public class Coffee : Beverage
    {
        public string RoastType { get; set; }
        public string Cream { get; set; }

        public Coffee (string name,  double price, string size, string roastTime, string cream)
        {
            Name = name;
            Price = price;
            Size = size;
            RoastType = roastTime;
            Cream = cream;
        }

        public Coffee()
        {
        }
    }
}

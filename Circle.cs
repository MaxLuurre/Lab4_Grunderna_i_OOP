using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_Grunderna_i_OOP
{
    internal class Circle
    {   
        //Declaring the int Field _radius and set it to private for ease of use within the class alone.
        private int _radius;

        //Constructor with an int parameter called radius
        public Circle(int radius)
        {  
            //setting our above mentioned field _radius to the value of the parameter radius
            _radius = radius;
        }

        //A method to calculate the Area and also the use of Math.PI require
        //a double to function properly so the compiler will us a so-called implicit cast to
        //automatically convert the returning value to a double.
        public double GetArea()
        {
            return _radius * _radius * Math.PI;
        }
    }
}

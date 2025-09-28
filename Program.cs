namespace Lab4_Grunderna_i_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //creating an objekt of the class Circle called circle1 with the radius of 5
            Circle circle1 = new Circle(5);
            
            //creating an objekt of the class Circle called circle2 with the radius of 6
            Circle circle2 = new Circle(6);

            
            //typing out the the result by using the objects of the class and calling its method
            //aswell as presenting it neatly with string interpolation in two sentences.
            Console.WriteLine($"Arean av cirkeln med radie 5 är {circle1.GetArea()}");
            
            Console.WriteLine($"Arean av cirkeln med radie 6 är {circle2.GetArea()}");
        }
    }
}

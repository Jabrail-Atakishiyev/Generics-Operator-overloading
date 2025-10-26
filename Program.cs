//Bir PrintValue<T>(T value) metodu yaz, hansı ki, fərqli tiplərdəki dəyərləri ekrana yazsın.
//using System;
//class Program
//{
//    static void PrintValue<T>(T value)
//    {
//        Console.WriteLine(value);
//    }
//    static void Main(string[] args)
//    {
//        PrintValue<int>(40);
//        PrintValue<string>("Ronaldo");
//        PrintValue<bool>(true);
//        PrintValue<double>(Math.PI);
//    }
//}







// Operator overloading
//using System;
//class Point
//{
//    public double X; 
//    public double Y;
//    public Point(double x, double y)
//    {
//        this.X = x;
//        this.Y = y;
//    }
//    public static Point operator +(Point a, Point b)
//    {
//        return new Point(a.X + b.X, a.Y + b.Y);
//    }
//    public override string ToString()
//    {
//        return $"({X}, {Y})";
//    }

//}  
//class Program
//{
//    static void Main(string[] args)
//    {
//        Point a = new Point(1, 2);
//        Point b = new Point(2, 3);
//        Point c = a + b;
//        Console.WriteLine(c);
//    }
//}



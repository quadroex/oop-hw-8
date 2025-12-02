using System;

//Порушення якого принципу привело до невірного результату? Які шляхи вирішення?
//Порушено Liskov Substitution Principle, з математичної точки зору квадрат - це прямокутник,
//але в програмуванні їх поведінка відрізняється, тому вони не повинні наслідуватися один від одного.

interface IShape
{
    int GetArea();
}

class Rectangle : IShape
{
    public int Width { get; set; }
    public int Height { get; set; }

    public int GetArea()
    {
        return Width * Height;
    }
}

class Square : IShape
{
    public int Side { get; set; }

    public int GetArea()
    {
        return Side * Side;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Rectangle rect = new Rectangle();
        rect.Width = 5;
        rect.Height = 10;

        Console.WriteLine(rect.GetArea());

        Square sqr = new Square();
        sqr.Side = 5;
        sqr.Side = 10;

        Console.WriteLine(sqr.GetArea());

        Console.ReadKey();

        /*
        Rectangle rect = new Square();
        rect.Width = 5;
        rect.Height = 10;

        Console.WriteLine(rect.GetRectangleArea());
        //Відповідь 100? Що не так???
        Console.ReadKey();
        */
    }
}
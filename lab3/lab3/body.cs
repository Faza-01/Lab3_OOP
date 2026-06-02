using System;

// Базовий абстрактний клас
public abstract class Body
{
    public abstract double GetSurfaceArea();
    public abstract double GetVolume();
}

// Клас Паралелепіпед
public class Parallelepiped : Body
{
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public Parallelepiped(double length, double width, double height)
    {
        Length = length;
        Width = width;
        Height = height;
    }

    public override double GetSurfaceArea()
    {
        return 2 * (Length * Width + Length * Height + Width * Height);
    }

    public override double GetVolume()
    {
        return Length * Width * Height;
    }
}

// Клас Куля
public class Ball : Body
{
    public double Radius { get; set; }

    public Ball(double radius)
    {
        Radius = radius;
    }

    public override double GetSurfaceArea()
    {
        return 4 * Math.PI * Math.Pow(Radius, 2);
    }

    public override double GetVolume()
    {
        return (4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);
    }
}
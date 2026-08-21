using System;
using System.Dynamic;
using System.Runtime.InteropServices;

namespace Triangles;

public class Triangle
{
    public double SideOne{get; private set;}
    public double SideTwo{ get; private set;}
    public double SideThree{ get; private set;}

    public Triangle(double side)
    {
        SideOne = side;
        SideTwo=side;
        SideThree=side;
    }

    public Triangle(double baseLength, double height)
    {
        SideOne = baseLength;
        SideTwo=Math.Sqrt(Math.Pow(height,2) + Math.Pow((baseLength/2),2));
        SideThree=SideTwo;

   }
    public Triangle(double sideOne, double sideTwo, double sideThree)
    {
        SideOne = sideOne;
        SideTwo=sideTwo;
        SideThree=sideThree;
    }

    public double GetPerimeter()
    {
        return SideOne+SideTwo+SideThree;
    }

    public double GetArea()
    {
        double sideSum = this.GetPerimeter()/2;
        return Math.Sqrt(sideSum * (sideSum-SideOne) * (sideSum-SideTwo)* (sideSum-SideThree));
    }

    
}

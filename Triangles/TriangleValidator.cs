using System;

namespace Triangles;

public static class TriangleValidator
{

    public static bool SideValidator(double side)
    {
        return side>0;     
    }

    public static bool ScaleneValidator(double sideOne, double sideTwo, double sideThree)
    {
        double[] values = {sideOne, sideTwo, sideThree};
        values.Sort();
        return values[2] < (values[1] + values[0]);
    }

}

namespace Triangles;


class Program
{
        const char COMMA = ',';
        const int EQUILATERAL = 1;
        const int ISOSCELES = 2;
        const int SCALENE = 3;
        const int MENU_LOWER = 0;
        const int MENU_UPPER = 3;
        const string MENU_SELECTION = "\nInvalid Input.\nPlease enter a number between 1-3 or 0 to exit! ";
        const string EQUALATERAL_SIDE = "Enter  the side of Equalateral Triangle";
        const string SIDE_INVALID = "Side must be greater than zero.\nPlease enter valid input: ";
        const string SIDE_INPUT = "\nEnter side of triangle: ";
        const string MENU="\n<1>. Equalateral Triangle\n<2>. Isosceles Triangle\n<3> Scalene Triangle\nPlease enter your selection (1-3 or 0 to Exit)";
    static void Main(string[] args)
    {

        // Keep this line intact
        Console.WriteLine("===========================");
        DisplayStrings(MENU);
        int selection = GetIntegerInput(MENU_SELECTION, MENU_LOWER, MENU_UPPER);
       
       switch (selection)
        {
            case 0:
                return;
                break;
            case 1:
                Equalateral();
                break;
            case 2:
          //      Isosceles();
                break;
            case 3:
          //      Scalene();
                break;
            default:
            break;
        }

        Console.WriteLine("===========================");

   }

    public static void  Equalateral()
    {
        DisplayStrings(SIDE_INPUT);
        double side = GetDoubleInput(SIDE_INVALID);
        Triangle triangle = new Triangle(side);
        Console.WriteLine("Perimeter is : {0} and Area is {1:2F}",triangle.GetPerimeter(), triangle.GetArea());

    }

     static double GetDoubleInput(string narration)
    {
        bool keepAsking = true;
        double input =0;
        while (keepAsking)
        {
            if (double.TryParse(Console.ReadLine(), out input))
            {
                if (TriangleValidator.SideValidator(input))
                {
                   keepAsking=false;
                }
            }
            else
            {
                Console.WriteLine(narration);
            }
        }
         return input;
    }





   static void DisplayStrings(string narration)
    {
        Console.WriteLine(narration);
    }

    static int GetIntegerInput(string narration, int lower, int upper)
    {
        bool keepAsking = true;
        int selection =0;
        while (keepAsking)
        {
            if (int.TryParse(Console.ReadLine(), out selection))
            {
                if (selection >= lower && selection<=upper)
                {
                   keepAsking=false;
                } else
                {
                    Console.WriteLine(MENU_SELECTION);
                }
            }
            else
            {
                Console.WriteLine(MENU_SELECTION);
            }
        }
         return selection;
    }

}
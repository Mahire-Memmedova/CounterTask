namespace CarArrayTask;

public static class MathHelper
{
    public static int Add(int a, int b)
    {
       return a + b; 
    }
    public static int Subtract(int a, int b)
    {
    return a - b;
    }
    public static int Multiply(int a, int b)
    {
       return a * b;
    }
    public static int Divide(int a, int b)
    {
       int c = 1;
       if (b == 0)
       {
          Console.WriteLine("0'a bolmek olmaz");
       }
       return c;
    }
}
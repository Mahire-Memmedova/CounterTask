namespace CarArrayTask.Extension;

public static class Extension
{
    public static int Pow(this int num, int a)
    {
    int result = 1;
    for (int i = 1; i <=a; i++)
    {
        result *= num;
    }
    return result;
    }
    
}
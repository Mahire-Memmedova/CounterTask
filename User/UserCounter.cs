using System.Globalization;

namespace CarArrayTask.User;

public static class UserCounter
{
    public static int TotalUsers { get; set; } 

    public static int RegisterUser()
    {
      
        return TotalUsers++;
       
    }
    public static void ShowCount()
    {
        Console.WriteLine(TotalUsers);
    }
}
namespace ConsoleApp.CLI;

public static class InputHandler
{
    public static String GetString(String msg)
    {
        String s = "";
        if(!String.IsNullOrEmpty(msg))
            Console.WriteLine(msg);
        s = Console.ReadLine();
        
        return s;
    }

    public static String[] GetCommand()
    {
        String s = GetString("");
        String[] tokens = s.Split(' ');
        return tokens;
    }
}
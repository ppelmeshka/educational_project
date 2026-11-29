namespace HelloWorld;
using static System.Console;


public static class ConsoleUI
{
    public void ShowTitle(string ivent)
    {
        switch (ivent)
        {
            case "startGame":
                ivent = "Подземелье и драконы";
                break;
            case "Person":
                ivent = "2";
                break;
            case "Dange":
                ivent = "3";
                break;
                
        }
        WriteLine("=========================================");
        Write("             ");
        WriteLine(ivent);
        WriteLine("=========================================");
    }


}
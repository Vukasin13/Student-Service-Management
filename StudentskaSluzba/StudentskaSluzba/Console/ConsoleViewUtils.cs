namespace StudentskaSluzba.Console;

static class ConsoleViewUtils
{
    public static int SafeInputInt()
    {
        int input;

        string rawInput = System.Console.ReadLine() ?? string.Empty;

        while (!int.TryParse(rawInput, out input))
        {
            System.Console.WriteLine("Uneti broj nije validan, pokusajte ponovo: ");

            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return input;
    }
}
namespace Wozcs.Utils;

class Reader
{
    
// Reads console, converts to lowercase so no case-sensitive issues occur
    public static string? LowReader()
    {
        return (Console.ReadLine()).ToLower();
    }

// reads txt file and prints
    public static void AsciiReader(string file, int maxLines)
    {
        string txtLine;
        int lineNum;
        StreamReader sr = new StreamReader(file);

        txtLine = sr.ReadLine();
        lineNum = 1;

        while (txtLine != null && lineNum <= maxLines)
        {
            lineNum += 1;
            Console.WriteLine(txtLine);
            txtLine = sr.ReadLine();
        }

        sr.Close();
    }
}
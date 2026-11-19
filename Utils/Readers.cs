namespace Wozcs.Utils;

class Reader
{
// Reads console, converts to lowercase so no case-sensitive issues occur
    public static string? LowReader()
    {
        return (Console.ReadLine()).ToLower();
    }

// reads txt file and prints
    public static void TextPrint(string file, int delay = 0, int firstLine = 0, int lastLine = 0)
    {
        string txtLine;
        int lineNum;
        if (File.Exists(file))
        {
            StreamReader sr = new StreamReader(file);

            txtLine = sr.ReadLine();
            lineNum = 1;

            while (txtLine != null)
            {
                if (firstLine == 0 && lastLine == 0)
                {
                    Console.WriteLine(txtLine);
                    Thread.Sleep(delay);
                }

                if (lineNum >= firstLine)
                {
                    if (lineNum <= lastLine)
                    {
                        Console.WriteLine(txtLine);
                        Thread.Sleep(delay);
                    }
                }

                lineNum++;
                txtLine = sr.ReadLine();
            }

            sr.Close();
        }
    }
}
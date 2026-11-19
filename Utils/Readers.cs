namespace Wozcs.Utils;

class Reader
{
    
// Reads console, converts to lowercase so no case-sensitive issues occur
    public static string? LowReader()
    {
        return (Console.ReadLine()).ToLower();
    }

// reads txt file and prints
    public static void TextPrint(string file, int delay = 0, int firstLine=0, int lastLine=0) {
        string txtLine;
        int lineNum;
        if (File.Exists(file)) {

            StreamReader sr = new StreamReader(file);
        
            txtLine = sr.ReadLine();
            lineNum = 1;
        
            while (txtLine != null) {
                if(firstLine == 0 && lastLine == 0)
                { 
                    Console.WriteLine(txtLine);
                    Thread.Sleep(delay);  
                }
                if (lineNum >= firstLine) {
                    if (lineNum <= lastLine) {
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
    
    // typewriter-like function
    public static void TypeWriter(string file, int delay = 0, int firstLine = 0, int lastLine = 0)
    {
        if (File.Exists(file))
        {
            StreamReader sr = new StreamReader(file);
            
            string textLine = sr.ReadLine();
            int lineNum = 1;
        
            Dictionary<int, string> textLines = new Dictionary<int, string>();
            
            while (textLine != null)
            {
                if (firstLine == 0 && lastLine == 0)
                {
                    textLines.Add(lineNum, textLine);
                }
                else if (lineNum >= firstLine && lineNum <= lastLine)
                {
                    textLines.Add(lineNum, textLine);
                }

                lineNum++;
                textLine = sr.ReadLine();
            }

            sr.Close();
        
            foreach (KeyValuePair<int, string> pair in textLines)
            {
                bool skip = false;                 // nulstilles for hver linje

                foreach (char c in pair.Value)
                {
                    Console.Write(c);

                    if (!skip && Console.KeyAvailable)
                    {
                        if (Console.ReadKey(true).Key == ConsoleKey.Enter)
                            skip = true;
                    }

                    if (!skip)
                        Thread.Sleep(delay);
                }
                Console.WriteLine();               // linjeskift efter hver linje
            }
        }
    }
    
    // Tage ikke imod fil, men tager imod tekst ligesom WriteLine.
    public static void TypeWriteLine(string text, int delay = 0)
    {
        int lineNum = 1;
    
        Dictionary<int, string> textLines = new Dictionary<int, string>();

        int checkNewLine = 0;
        string line = "";
        
        foreach (char c in text)
        {
            if (checkNewLine == 2)
            {
                textLines.Add(lineNum, line);
                lineNum++;
                line = "";
                checkNewLine = 0;
            }
            if (c == Convert.ToChar(@"\") || c == Convert.ToChar("n"))
            {
                checkNewLine++;
                if (c == Convert.ToChar("n") && checkNewLine != 1)
                {
                    line += c;
                }
            }
            else
            {
                line += c;
                checkNewLine = 0;
            }
        }
        
        foreach (KeyValuePair<int, string> pair in textLines)
        {
            bool skip = false;                 // nulstilles for hver linje

            foreach (char c in pair.Value)
            {
                Console.Write(c);

                if (!skip && Console.KeyAvailable)
                {
                    if (Console.ReadKey(true).Key == ConsoleKey.Enter)
                        skip = true;
                }

                if (!skip)
                    Thread.Sleep(delay);
            }
            Console.WriteLine();               // linjeskift efter hver linje
        }
    }
}
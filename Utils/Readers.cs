namespace Wozcs.Utils;

class Reader
{
    public static string Italic(string text) => "\x1b[3m" + text + "\x1b[0m";
    
// Reads console, converts to lowercase so no case-sensitive issues occur
    public static string? LowReader()
    {
        return Console.ReadLine()?.Trim().ToLower();
    }

// reads txt file and prints
    public static void TextPrint(string file, int delay = 0, int firstLine=0, int lastLine=0) {
        string txtLine;
        int lineNum;
        bool skip = false;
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
                        if (!skip) Thread.Sleep(delay);
                    }
                    if (!skip && Console.KeyAvailable)
                    {
                        if (Console.ReadKey(true).Key == ConsoleKey.Enter)
                            skip = true;
                    }
                }
                lineNum++;
                txtLine = sr.ReadLine();
            }
            sr.Close();
        }
    }
    
    // typewriter-like function
    public static void TypeWriter(string file, int delay = 0, ConsoleColor color = ConsoleColor.Cyan, int firstLine = 0, int lastLine = 0, char cursive = '"', char colorsign = '*') // NDP: Hvorfor er default cyan?
    { 
        bool italic = false;
        bool colored = false;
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
                bool skip = false; // nulstilles for hver linje

                foreach (char c in pair.Value)
                {
                    if (colorsign == c)
                    {
                        colored = !colored;
                        if (colored) Console.ForegroundColor = color;
                        if (!colored) Console.ForegroundColor = ConsoleColor.Gray;
                    }
                    if (cursive == c)
                    {
                        italic = !italic;
                        if (italic) Console.Write("\x1b[3m");   // til: før tegnet
                        if (!italic) Console.Write("\x1b[23m"); // fra: efter tegnet
                    }
                    else
                    {
                        if  (colorsign != c)
                        {
                            Console.Write(c);
                        }
                        
                    }
                    if (!skip && Console.KeyAvailable)
                    {
                        if (Console.ReadKey(true).Key == ConsoleKey.Enter)
                            skip = true;
                    }
                    if (!skip)
                        Thread.Sleep(delay);
                }

                Console.WriteLine(); // linjeskift efter hver linje 
            }
        }
    }
    
    // Tage ikke imod fil, men tager imod tekst ligesom WriteLine.
    public static void TypeWriteLine(string text, int delay = 0, ConsoleColor color = ConsoleColor.Cyan, int firstLine = 0, int lastLine = 0, char cursive = (char)39 , char colorsign = '^')
    {
        int lineNum = 1;
     
        Dictionary<int, string> textLines = new Dictionary<int, string>();

        string line = "";
        int charNum = 1;
        
        foreach (char c in text)
        {
            if (c == (char)10)// Convert.ToChar(@"\") || c == Convert.ToChar("n")) // her der tjekker du om der er et \n (åbenbart kun en character!), og hvis der er skal du ikke skrive det men lave newline
            {
                textLines.Add(lineNum, line);
                lineNum++;
                line = "";
            } else
            {
                line += c;
                if (charNum == text.Length)
                {
                    textLines.Add(lineNum, line);
                }
            }
            charNum++;
        }

        bool italic = false;
        bool colored = false;
        
        foreach (KeyValuePair<int, string> pair in textLines)
        {
            bool skip = false; // nulstilles for hver linje

            foreach (char c in pair.Value)
            {
                if (colorsign == c)
                {
                    colored = !colored;
                    if (colored) Console.ForegroundColor = color;
                    if (!colored) Console.ForegroundColor = ConsoleColor.Gray;
                }
                if (cursive == c)
                {
                    italic = !italic;
                    if (italic) Console.Write("\x1b[3m");   // til: før tegnet
                    if (!italic) Console.Write("\x1b[23m"); // fra: efter tegnet
                }
                else
                {
                    if  (colorsign != c)
                    {
                        Console.Write(c);
                    }
                        
                }
                if (!skip && Console.KeyAvailable)
                {
                    if (Console.ReadKey(true).Key == ConsoleKey.Enter)
                        skip = true;
                }
                if (!skip)
                    Thread.Sleep(delay);
            }

            Console.WriteLine(); // linjeskift efter hver linje 
        }
    }
}
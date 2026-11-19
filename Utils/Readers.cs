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

            int charNum = 1;
        
            foreach (KeyValuePair<int, string> pair in textLines)
            {
                foreach (char c in pair.Value)
                {
                    if (charNum == pair.Value.Length)
                    {
                        Console.WriteLine(c);
                        charNum = 1;
                        Thread.Sleep(delay);
                    }
                    else
                    {
                        Console.Write(c);
                        charNum++;
                        Thread.Sleep(delay);
                    }
                }
            }
        }
    }
}
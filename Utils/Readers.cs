namespace Wozcs.Utils;

class Reader
{
    
// Reads console, converts to lowercase so no case-sensitive issues occur
    public static string? LowReader()
    {
        return (Console.ReadLine()).ToLower();
    }

// reads txt file and prints
    public static void AsciiReader(string file, int firstLine, int lastLine) {
        string txtLine;
        int lineNum;
        StreamReader sr = new StreamReader(file);
    
        txtLine = sr.ReadLine();
        lineNum = 1;
    
        while (txtLine != null) {
            if (lineNum >= firstLine) {
                if (lineNum <= lastLine) {
                    Console.WriteLine(txtLine);
                }
            }
            lineNum++;
            txtLine = sr.ReadLine();
        }
        sr.Close();
    }
    
    public static void AsciiReader(string file) {
        string txtLine;
        int lineNum;
        StreamReader sr = new StreamReader(file);
    
        txtLine = sr.ReadLine();
        lineNum = 1;
    
        while (txtLine != null) {
            Console.WriteLine(txtLine);
            lineNum++;
            txtLine = sr.ReadLine();
        }
        sr.Close();
    }
    public static void SlowAscii(string file, int firstLine, int lastLine, int delay) {
        string txtLine;
        int lineNum;
        StreamReader sr = new StreamReader(file);
    
        txtLine = sr.ReadLine();
        lineNum = 1;
    
        while (txtLine != null) {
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
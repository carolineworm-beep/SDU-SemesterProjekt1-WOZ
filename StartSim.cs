bool gameRunning = true;

// Variables
string startupName = "No start-up name given";
// string[] namesArray = {"ddd","dd3"};
int choiceNum = 1;

// Point variable(s)
int point;

// States
bool introScreen = true;
bool mainState = false;

// Main loop
while (gameRunning) {
    if (introScreen) {
        // ASCII art
        Console.WriteLine("Welcome to Start-up Simulator. ~~~");
        Console.WriteLine("Enter start-up name: ");
        startupName = Console.ReadLine();
        introScreen = false;
        mainState = true;
    }
    
    if (mainState) {
        // ASCII name art
        if (choiceNum == 1;) {
            Console.WriteLine("introScreen done, name is: "+startupName);
            Console.WriteLine("(desc) move to (rooms)\n1. Sharktank\n2. Mom and Dads garage\n3. Sketchy Business Man");
            string roomChoice = Console.ReadLine();
            if (roomChoice == "1") {
                Console.WriteLine("r1");
                choiceNum += 1;
            } else if (roomChoice == "2") {
                Console.WriteLine("r2");
                choiceNum += 1;
            } else if (roomChoice == "3") {
                Console.WriteLine("r3");
                choiceNum += 1;
            } else {
                Console.WriteLine("not a valid option!");
            }
            //foreach (int i in namesArray) {Console.WriteLine(i);}
        }
        if (choiceNum == 2) {
            Console.WriteLine("You moved on!"); break;
        }
    }
}
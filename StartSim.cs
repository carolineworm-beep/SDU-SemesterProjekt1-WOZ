bool gameRunning = true;

// Variables
string startupName = "No start-up name given";
// string[] namesArray = {"ddd","dd3"};
int choiceNum = 0;
int money = 0;
int shadiness = 0; 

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
        Console.WriteLine("Make interactive introduction to game, phone rings or someting idk");

        // Sitting in room watching tv (news)
        // talking about profit in chocolate industry and pros / cons
        // make own chocolate start up
        // Rest of game
        
        Console.WriteLine("Enter start-up name: ");
        startupName = Console.ReadLine();
        
        // State ´change
        introScreen = false;
        mainState = true;
    }
    
    if (mainState) {
        // ASCII name art
        if (choiceNum == 0) {
            Console.WriteLine("introScreen done, name is: "+startupName);
            Console.WriteLine("INSERT STATS"); // money, points, 
            Console.WriteLine("(desc) move to (rooms)\n1. Sharktank\n2. Mom and Dads garage\n3. Sketchy Business Man");
            // AFTER (desc) INSERT UPDATED OBJECTS, SUCH AS PC WITH SALGSINDEKS UPDATE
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
        if (choiceNum == 1) {
            Console.WriteLine("You moved on!"); break;
        }
    }
}

public class Rooms { // rooms and choices should ideally be in here
}

public class Highscore {
}

public class GameEnd {
}

public class Animations { // NOT NECCESSARY!!!!
}

public class Objects {
}

public class Computer:Objects {
}

public class Phone:Objects {
}

public class Contacts:Phone {
}
//ARRAYS
// string[] names = ["Kappa", "Chungus", "Bomba", "Kirk"];
// int IntButTest = Random.Shared.Next(names.Length);
// Console.WriteLine(names[IntButTest]);
// Console.ReadLine();
//Kräver lite mindre minne än listor
//FOR LOOP
// string[] names = ["Kappa", "Chungus", "Bomba", "Kirk"];
// for(int i = 0; i < names.Length; i++)
// {
//     Console.WriteLine(names[i]);
// }
//LISTOR
// List<string> names = ["kappa", "Chungus", "Bomba", "Kirk"];
// names.Add("Peko");
// names.Remove("Kappa");
// names.RemoveAt(2);
//Kräver lite mer minne än arrayer
//METODER
//public void VrakaHalsning(string namn)
// {
//     Console.WriteLine("Hej, " + namn + "!");
// }
// VrakaHalsning("Anna"); // Skriver ut: Hej, Anna!
//METODER
//Kappa();
//Kappa();
//static void Kappa()
//{
//Console.WriteLine("Chungi");
//} //Det som finns i static voiden blir en "metod" som anropas när man använder metodens slop.
//
//KLASSER
//Enemy e1 = new();
//Hero h1 = new();
//
//e1.Name = "Martin";
//e1.Hp = 3;
//
//h1.Hp -= e1.Attack();
//
//class Enemy[
//public string Name;
//public int Hp;
//]
//class Hero[
//public int Hp;
//]
// //Lägger individuella intsloppar på enemy som klassats fr.
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Transactions;

Console.WriteLine("Nyahello, World!");
Console.ReadLine();
bool GoGetter = false;
bool ThisIsABoolean = true;
bool Slots = false;
bool Pewlette = false;
bool Blackjack = false;
bool PekoRouStart = false;
bool SpinnyWinnyStart = false;
bool Red = false;
bool Black = false;
bool Green = false;

int Wallet = 50;
int Earnings = 0;
int ChanceUpperSlots = 0;
int SlotsBonusChance = 0;
int RouletteRoll = 0;
string RouletteColor;

string[] ThisIsAnArray = ["|E|", "|D|", "|C|", "|B|", "|A|"];
int Slot1 = 0;
int Slot2 = 0;
int Slot3 = 0;



while (ThisIsABoolean == true)
{
    Console.Clear();
    Console.WriteLine("Welcome to the casino! Would you like to play? Y/N");
    string FeelingLucky = Console.ReadLine();
    FeelingLucky = FeelingLucky.ToLower();
    if (FeelingLucky == "y")
    {
        GoGetter = true;
    }
    else
    {
        Console.Clear();
        Console.WriteLine("You leave the casino... But you return the next day all the same.");
    }
    while (GoGetter == true)
    {
        Console.Clear();
        Console.WriteLine("Before you lie three different options.");
        Console.WriteLine("1. Peko Slots");
        Console.WriteLine("2. Peko Roulette");
        Console.WriteLine("3. Black Peko");
        Console.WriteLine();
        Console.WriteLine($"Current balance: {Wallet}$");
        Console.WriteLine();
        Console.WriteLine("Which one would you like to play? 1/2/3");
        string DecisionsDecisions = Console.ReadLine();
        if (DecisionsDecisions == "1") //Slot here
        {
            Slots = true;
            while (Slots == true)
            {
                Console.Clear();
                Console.WriteLine("The big, menacing slot machine calls to you.");
                Console.WriteLine();
                Console.WriteLine("5$ - Pull the lever? Y/N");
                Console.WriteLine();
                Console.WriteLine($"Current balance: {Wallet}$");
                string LeverPull = Console.ReadLine();
                LeverPull = LeverPull.ToLower();
                if (LeverPull == "y" && Wallet >= 5)
                {
                    if (SlotsBonusChance >= 5)
                    {
                        ChanceUpperSlots = 5;
                    }
                    else
                    {
                        ChanceUpperSlots = 2;
                    }

                    Console.Clear();
                    Console.WriteLine("You pull the lever! -5$");
                    Wallet = Wallet - 5;
                    Console.WriteLine();
                    Slot1 = Random.Shared.Next(5);
                    Slot2 = Random.Shared.Next(5);
                    Slot3 = Random.Shared.Next(5);
                    while (Slot1 != Slot2 && ChanceUpperSlots > 0 || Slot1 != Slot3 && ChanceUpperSlots > 0)
                    {
                        Slot1 = Random.Shared.Next(5);
                        Slot2 = Random.Shared.Next(5);
                        Slot3 = Random.Shared.Next(5);
                        ChanceUpperSlots = ChanceUpperSlots - 1;
                    }
                    Console.Write(ThisIsAnArray[Slot1]);
                    Console.Write(ThisIsAnArray[Slot2]);
                    Console.WriteLine(ThisIsAnArray[Slot3]);
                    // Shove in slots mechanics here, please.
                    if (Slot1 == Slot2 && Slot1 == Slot3)
                    {
                        Earnings = Slot1 * 10 + 20;
                        Console.WriteLine();
                        Console.WriteLine($"Congrats! You just won{Earnings}$!");
                        Wallet = Wallet + Earnings;
                        Console.ReadLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Aw dang it, you lost!");
                        Console.ReadLine();
                        SlotsBonusChance = SlotsBonusChance + 1;
                    }
                }
                else if (LeverPull == "n")
                {
                    Console.Clear();
                    Console.WriteLine("You don't pull the lever.");
                    Console.ReadLine();
                    Slots = false;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Invalid action!");
                    Console.ReadLine();
                }
                if (Wallet <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Oh boy, you lost all of it... How unfortunate!");
                    Console.WriteLine();
                    Console.WriteLine("Welp, guess that means better luck next time!");
                    Console.ReadLine();
                    Console.Clear();
                    Console.WriteLine();
                    Console.WriteLine("You lose - The end");
                    Console.ReadLine();
                    ThisIsABoolean = false;
                    GoGetter = false;
                    Slots = false;
                }
            }
        }
        else if (DecisionsDecisions == "2") //Rou here
        {
            Pewlette = true;
            while (Pewlette == true)
            {
                Console.Clear();
                Console.WriteLine("Welcome to the roulette table!");
                Console.WriteLine();
                Console.WriteLine("Would you like an introduction? Y/N");
                string PewLetteTut = Console.ReadLine();
                PewLetteTut = PewLetteTut.ToLower();
                if (PewLetteTut == "y")
                {
                    //Write tutorial here
                    Console.Clear();
                    Console.WriteLine();
                }
                else if (PewLetteTut == "n")
                {
                    PekoRouStart = true;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("That's an invalid input!");
                    Console.WriteLine();
                    Console.ReadLine();
                }
                while (PekoRouStart == true) //Här börjar själva spelsloppen
                {
                    Console.Clear();
                    Console.WriteLine("A round colorful roulette table stands before you.");
                    Console.WriteLine();
                    Console.WriteLine($"Current balance: {Wallet}$");
                    Console.WriteLine("Do you want to play a round? Y/N");
                    string RouWantPlay = Console.ReadLine();
                    RouWantPlay = RouWantPlay.ToLower();
                    if (RouWantPlay == "y")
                    {
                        Console.Clear();
                        SpinnyWinnyStart = true;
                        while (SpinnyWinnyStart == true)
                        {
                            if (Wallet <= 0) //Out of money = end game here
                            {
                                Console.Clear();
                                Console.WriteLine("You've run out of funds... Game over.");
                                Console.ReadLine();
                                SpinnyWinnyStart = false;
                                PekoRouStart = false;
                                Pewlette = false;
                                GoGetter = false;
                                ThisIsABoolean = false;
                            }

                            if (Wallet > 0) //Roulette begins from here if funds are sufficient
                            {
                                Console.Clear();
                                Console.WriteLine("You decide to play a round of roulette!");
                                Console.WriteLine();
                                Console.WriteLine("How much would you like to bet? (Min 1$)");
                                Console.WriteLine($"Current balance: {Wallet}$");
                                string BetRoulette = Console.ReadLine();
                                if (int.TryParse(BetRoulette, out int BetRouletteInt) && BetRouletteInt <= Wallet)
                                {
                                    Console.Clear();
                                    Console.WriteLine($"You've decided to bet {BetRouletteInt}$!");
                                    Console.WriteLine();
                                    Console.WriteLine("Would you like to bet on:");
                                    Console.WriteLine("1. Red (Uneven numbers / Win double your bet)");
                                    Console.WriteLine("2. Black (Even numbers / Win double your bet)");
                                    Console.WriteLine("3. Green (Zero / 15x your bet)");
                                    Console.WriteLine("4. Return");
                                    Console.WriteLine();
                                    Console.WriteLine("Which one would you like to bet on? 1/2/3/4");
                                    string BetChoiceRoulette = Console.ReadLine(); //Note to self: Kan behövas loop till nästa lektion
                                                                                   //Note to self: 0-36 Roulette brickor, 0 är grön.
                                    if (BetChoiceRoulette == "1") //Red Roulette Choice
                                    {
                                        Console.Clear();
                                        RouletteRoll = Random.Shared.Next(37);
                                        if (RouletteRoll == 1 || RouletteRoll == 3 || RouletteRoll == 5 || RouletteRoll == 7 || RouletteRoll == 9 || RouletteRoll == 11 || RouletteRoll == 13 || RouletteRoll == 15 || RouletteRoll == 17 || RouletteRoll == 19 || RouletteRoll == 21 || RouletteRoll == 23 || RouletteRoll == 25 || RouletteRoll == 27 || RouletteRoll == 29 || RouletteRoll == 31 || RouletteRoll == 33 || RouletteRoll == 35)
                                        {
                                            RouletteColor = "Red";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine();
                                            Console.WriteLine($"You won {BetRouletteInt * 2}$!");
                                            Wallet = Wallet + BetRouletteInt * 2;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                        else if (RouletteRoll == 2 || RouletteRoll == 4 || RouletteRoll == 6 || RouletteRoll == 8 || RouletteRoll == 10 || RouletteRoll == 12 || RouletteRoll == 14 || RouletteRoll == 16 || RouletteRoll == 18 || RouletteRoll == 20 || RouletteRoll == 22 || RouletteRoll == 24 || RouletteRoll == 26 || RouletteRoll == 28 || RouletteRoll == 30 || RouletteRoll == 32 || RouletteRoll == 34 || RouletteRoll == 36)
                                        {
                                            RouletteColor = "Black";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine($"You lost... -{BetRouletteInt}$");
                                            Wallet = Wallet - BetRouletteInt;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                        else if (RouletteRoll == 0)
                                        {
                                            RouletteColor = "Green";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine($"You lost... -{BetRouletteInt}$");
                                            Wallet = Wallet - BetRouletteInt;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                    }
                                    else if (BetChoiceRoulette == "2") //Black Roulette Choice
                                    {
                                        Console.Clear();
                                        RouletteRoll = Random.Shared.Next(37);
                                        if (RouletteRoll == 1 || RouletteRoll == 3 || RouletteRoll == 5 || RouletteRoll == 7 || RouletteRoll == 9 || RouletteRoll == 11 || RouletteRoll == 13 || RouletteRoll == 15 || RouletteRoll == 17 || RouletteRoll == 19 || RouletteRoll == 21 || RouletteRoll == 23 || RouletteRoll == 25 || RouletteRoll == 27 || RouletteRoll == 29 || RouletteRoll == 31 || RouletteRoll == 33 || RouletteRoll == 35)
                                        {
                                            RouletteColor = "Red";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine($"You lost... -{BetRouletteInt}$");
                                            Wallet = Wallet - BetRouletteInt;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                        else if (RouletteRoll == 2 || RouletteRoll == 4 || RouletteRoll == 6 || RouletteRoll == 8 || RouletteRoll == 10 || RouletteRoll == 12 || RouletteRoll == 14 || RouletteRoll == 16 || RouletteRoll == 18 || RouletteRoll == 20 || RouletteRoll == 22 || RouletteRoll == 24 || RouletteRoll == 26 || RouletteRoll == 28 || RouletteRoll == 30 || RouletteRoll == 32 || RouletteRoll == 34 || RouletteRoll == 36)
                                        {
                                            RouletteColor = "Black";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine();
                                            Console.WriteLine($"You won {BetRouletteInt * 2}$!");
                                            Wallet = Wallet + BetRouletteInt * 2;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                        else if (RouletteRoll == 0)
                                        {
                                            RouletteColor = "Green";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine($"You lost... -{BetRouletteInt}$");
                                            Wallet = Wallet - BetRouletteInt;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                    }
                                    else if (BetChoiceRoulette == "3") //Green Roulette Choice
                                    {
                                        Console.Clear();
                                        RouletteRoll = Random.Shared.Next(37);
                                        if (RouletteRoll == 1 || RouletteRoll == 3 || RouletteRoll == 5 || RouletteRoll == 7 || RouletteRoll == 9 || RouletteRoll == 11 || RouletteRoll == 13 || RouletteRoll == 15 || RouletteRoll == 17 || RouletteRoll == 19 || RouletteRoll == 21 || RouletteRoll == 23 || RouletteRoll == 25 || RouletteRoll == 27 || RouletteRoll == 29 || RouletteRoll == 31 || RouletteRoll == 33 || RouletteRoll == 35)
                                        {
                                            RouletteColor = "Red";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine($"You lost... -{BetRouletteInt}$");
                                            Wallet = Wallet - BetRouletteInt;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                        else if (RouletteRoll == 2 || RouletteRoll == 4 || RouletteRoll == 6 || RouletteRoll == 8 || RouletteRoll == 10 || RouletteRoll == 12 || RouletteRoll == 14 || RouletteRoll == 16 || RouletteRoll == 18 || RouletteRoll == 20 || RouletteRoll == 22 || RouletteRoll == 24 || RouletteRoll == 26 || RouletteRoll == 28 || RouletteRoll == 30 || RouletteRoll == 32 || RouletteRoll == 34 || RouletteRoll == 36)
                                        {
                                            RouletteColor = "Black";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine($"You lost... -{BetRouletteInt}$");
                                            Wallet = Wallet - BetRouletteInt;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                        else if (RouletteRoll == 0)
                                        {
                                            RouletteColor = "Green";
                                            Console.WriteLine();
                                            Console.WriteLine("You watch the roulette table spin...");
                                            Console.ReadLine();
                                            Console.WriteLine($"The marble landed on {RouletteRoll}, it's {RouletteColor}!");
                                            Console.WriteLine();
                                            Console.WriteLine($"You won {BetRouletteInt * 15}$!");
                                            Wallet = Wallet + BetRouletteInt * 15;
                                            Console.WriteLine($"Current balance: {Wallet}$");
                                            Console.ReadLine();
                                        }
                                    }
                                    else if (BetChoiceRoulette == "4") //Return
                                    {
                                        SpinnyWinnyStart = false;
                                        Console.Clear();
                                    }
                                    else //Invalid input!
                                    {
                                        Console.Clear();
                                        Console.WriteLine();
                                        Console.WriteLine("That's not a valid input!");
                                        Console.ReadLine();
                                    }

                                }
                            }
                        }
                    }
                    else if (RouWantPlay == "n") //Option to leave
                    {
                        Console.Clear();
                        Console.WriteLine();
                        Console.WriteLine("Why'd you even come here in the first place..?");
                        Console.WriteLine();
                        Console.WriteLine("You leave the table.");
                        Console.ReadLine();
                        PekoRouStart = false;
                        Pewlette = false;
                    }
                    else
                    {
                        Console.WriteLine("That's not a valid input!");
                        Console.ReadLine();
                        Console.Clear();
                    }
                }
            }
        }
        else if (DecisionsDecisions == "3") //Blj here
        {

        }
        else
        {
            Console.WriteLine("That's not a valid input!");
            Console.ReadLine();
            Console.Clear();
        }
    }
}

static void ThisIsAMethod()
{

}

// class Shotty {
//     public int Order;
//     public bool YesChargNo;
// }
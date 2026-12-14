using System.Threading.Channels;

int playerHealth = 20;
int CPUHealth = 20;
int CPUdef = 0;
int playerDef = 0;
int playerAtk = 0;
int CPUAtk = 0;
int doubleRoll = 0;
int CPUdoubleRoll = 0;
Random roll = new Random();
bool playAgian = true;

Console.WriteLine("hit a button to play");

Console.ReadKey();

Console.WriteLine("Name your character");

string charName = Console.ReadLine();

for (int i = 1; i > 0 && playAgian == true && CPUHealth > 0 && playerHealth > 0; )
{
    int dieRoll = roll.Next(1, 7);
    int CPUdieRoll = roll.Next(1, 7);

    if (doubleRoll == 6 && dieRoll == 6)
    {
        playerHealth += 5;
    }

    if (CPUdoubleRoll == 6 && CPUdieRoll == 6)
    {
        CPUHealth += 5;
        Console.WriteLine("The enemy has healed 5 health");
    }

    doubleRoll = dieRoll;
    CPUdoubleRoll = CPUdieRoll;

    if (dieRoll == 1)
    {
        playerDef =+ 1;
        Console.WriteLine(charName + " grows fatter, +1 DEF");
    }

    if (CPUdieRoll == 1)
    {
        CPUdef = +1;
        Console.WriteLine("The enemy grows fatter, +1 CPU DEF");
    }

    if (dieRoll == 6)
    {
        playerAtk = +1;
        Console.WriteLine(charName + " grows stronger, +1 attack");
    }

    if (CPUdieRoll == 6)
    {
        CPUAtk = +1;
        Console.WriteLine("The enemy grows stronger, +1 CPU attack");
    }

    Console.WriteLine("The enemy took " + dieRoll + " damage.");

    CPUHealth -= playerAtk+(dieRoll - CPUdef);

    Console.ReadKey();

    Console.WriteLine(charName + " took " + CPUdieRoll + " damage.");

    playerHealth -= (CPUAtk+(CPUdieRoll - playerDef));

    Console.WriteLine(charName + "'s health is now " + playerHealth);

    Console.WriteLine("The enemy's health is now " + CPUHealth);

    if (CPUHealth < 0)
    {
        Console.WriteLine("You Win");

        Console.WriteLine("would you like to play again? y/n");

        if (Console.ReadKey().KeyChar == 'y')
        {
            playAgian = true;
            playerHealth = 20;
            CPUHealth = 20;
        }
        else if (Console.ReadKey().KeyChar == 'n')
        {
            playAgian = false;
            break;
        }
    }

    if (playerHealth < 0)
    {
        Console.WriteLine("you lose");

        Console.WriteLine("would you like to play again? y/n");

        if (Console.ReadKey().KeyChar == 'y')
        {
            playAgian = true;
            playerHealth = 20;
            CPUHealth = 20;
        }
        else if (Console.ReadKey().KeyChar == 'n')
        {
            playAgian = false;
            break;
        }
    }

}
using System.Threading.Channels;

int playerHealth = 20;
int CPUHealth = 20;
int CPUdef = 0;
int playerDef = 0;
int playerAtk = 0;
int CPUAtk = 0;
Random roll = new Random();
bool playAgian = true;

Console.WriteLine("hit a button to play");

Console.ReadKey();

for (int i = playerHealth; i > 0 && playAgian == true && CPUHealth > 0 && playerHealth > 0; )
{

    int dieRoll = roll.Next(1, 7);
    int CPUdieRoll = roll.Next(1, 7);

    if (dieRoll == 1)
    {
        playerDef =+ 1;
        Console.WriteLine("you grow fatter, +1 DEF");
    }

    if (CPUdieRoll == 1)
    {
        CPUdef = +1;
        Console.WriteLine("The enemy grows fatter, +1 CPU DEF");
    }

    if (dieRoll == 6)
    {
        playerAtk = +1;
        Console.WriteLine("You grow stronger, +1 attack");
    }

    if (CPUdieRoll == 6)
    {
        CPUAtk = +1;
        Console.WriteLine("The enemy grows stronger, +1 CPU attack");
    }

    Console.WriteLine("The enemy took " + dieRoll + " damage.");

    CPUHealth -= playerAtk+(dieRoll - CPUdef);

    Console.ReadKey();

    Console.WriteLine("You took " + CPUdieRoll + " damage.");

    playerHealth -= (CPUAtk+(CPUdieRoll - playerDef));

    Console.WriteLine("Your health is now " + playerHealth);

    Console.WriteLine("The enemy's health is now " + CPUHealth);

    Console.ReadKey();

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
    else
    {
        playAgian = false;

    }
}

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
    else
    {
        playAgian = false;

    }
}
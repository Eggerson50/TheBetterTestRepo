int playerHealth = 20;
int CPUHealth = 20;
Random roll = new Random();
bool playAgian = true;

Console.WriteLine("hit a button to play");

Console.ReadKey();

for (int i = playerHealth; i > 0 && playAgian == true && CPUHealth > 0 && playerHealth > 0; )
{

    int dieRoll = roll.Next(1, 7);
    int CPUdieRoll = roll.Next(1, 7);

    Console.WriteLine("The enemy took " + dieRoll + " damage.");

    CPUHealth -= dieRoll;

    Console.ReadKey();

    Console.WriteLine("You took " + CPUdieRoll + " damage.");

    playerHealth -= CPUdieRoll;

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
        else
        {
            playAgian = false;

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
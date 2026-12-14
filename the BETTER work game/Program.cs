int playerHealth = 20;
int CPUHealth = 20;
Random roll = new Random();
bool playAgian = true;

Console.WriteLine("hit a button to play");

Console.ReadKey();

for (int i = playerHealth; i > 0 && playAgian == true; )
{

    int dieRoll = roll.Next(1, 7);
    int CPUdieRoll = roll.Next(1, 7);

    Console.WriteLine("You rolled a " + dieRoll);
    
    Console.ReadKey();

    Console.WriteLine("The enemy rolled a " + CPUdieRoll);

    Console.ReadKey();
}

if (playerHealth < 0)
{
    Console.WriteLine("you lose");
}

if (CPUHealth < 0)
{
    Console.WriteLine("You Win");
}
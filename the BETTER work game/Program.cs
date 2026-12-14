int playerHealth = 20;
int CPUHealth = 20;
Random roll = new Random();
int dieRoll = roll.Next(1, 7);

Console.WriteLine("hit a button to play");

Console.ReadKey();

Console.WriteLine("You rolled a " + dieRoll);

if (playerHealth > 0)
{
    Console.WriteLine("you lose");
}

if (CPUHealth > 0)
{
    Console.WriteLine("You Win");
}
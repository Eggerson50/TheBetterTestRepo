# A **BETTER** work game
this is a ~~diddy~~ console game made for bordom and to figure out how git works  it features a command prompt interface and a simple text based game where you roll dice and see who gets the higher number  
some of the features include
1. rolling dice to determine damage
2. a simple health system
3. a stat system that can effect gameplay by rolling specific numbers
4. the ability to name a character and have that name displayed in the game
5. validation regarding the user's name inputted so they always have a capital letter at the start of their name
this works by rolling 2 random numbers and having a number taken away from what was rolled. e.g.

```csharp``

    Console.WriteLine(charName + " took " + CPUdieRoll + " damage.");

    playerHealth -= (CPUAtk+(CPUdieRoll - playerDef));

    Console.WriteLine(" ");

    if (playerHealth < 0)
    {
        Console.WriteLine("you took a critical hit");
    }
    else
    {
        Console.WriteLine(charName + "'s health is now " + playerHealth);
    }
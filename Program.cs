using System;
using GameLab.Core;
using GameLab.Strategies;

class Program
{
    static void Main()
    {
        var game = new Game(new SimpleGameStrategy());

        game.OnGameMessage += Console.WriteLine;

        game.AddPlayer(new Player("Player 1"));
        game.AddPlayer(new Player("Player 2"));

        game.Start();
    }
}
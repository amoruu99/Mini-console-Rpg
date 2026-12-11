using System;
using System.Collections.Generic;
using MiniRpg.Asset;
using MiniRpg.DataFlow;
using MiniRpg.Entity;

namespace MiniRpg;

public class Program
{    
    public static void Main()
    {
        /*GameFlow gameFlow = new GameFlow();
        gameFlow.StartGame();*/
        Town town = WorldBuilder.GetTownOfLumina();
        town.Enter();
    }
}



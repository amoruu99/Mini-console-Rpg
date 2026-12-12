using MiniRpg.DataFlow;
using MiniRpg.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniRpg.Asset
{
    internal static class WorldBuilder
    {
        public static Town GetTownOfLumina()
        {
            return new Town(
            "Town of Lumina",
            new[] {
            "The town of Lumina lives up to its name. Soft, glowing crystals float",
            "above the cobblestone streets, pushing back the dark wilderness you just left.",
            "",
            "It is not a noisy city, but a quiet sanctuary. Other lone wanderers and",
            "mercenaries stand near the alleyways, keeping to themselves.",
            "",
            "Near the center of the town stands the Adventurer's Guild. Its wooden doors",
            "are wide open, offering a fresh start to anyone willing to risk their life.",
            },
            new Dictionary<string, BaseLocation>
            {
            {"1", new Guild("Lumina Guild", new[] {"Where adventurers gather to take a quest"})},
            {"2", new Inn("Quiet Inn", new[] {"Save and Rest"})},
            {"3", new WestPointGate("West Point Gate", new[] {"Explore or Combat"})}
            });
        }        
    }

    internal static class DungeonBuilder
    {
        public static BaseLocation ForestEnterance()
        {
            return new World(
            "Whishpering Woods Forest",
            new[] {
            "[ Area: The Whispering Woods ]",
            "",
            "Sunlight barely pierces through the thick green canopy above.",
            "The wind rustles the leaves, making a sound like distant, hushed voices.",
            "",
            "Small tracks in the mud suggest that weak monsters, like slimes and",
            "stray goblins, roam this area. It is a good place for a rookie to train.",
            "",
            "[ Actions ]",
            "[1] Search for weak monsters (Fight)",
            "[2] Forage for herbs (Gather)",
            "[3] Return to Lumina"
            },
            new Dictionary<string, BaseLocation>
            {
                {"1", new CombatZone("Search for monsters", new [] {"Fight"}) },
                /*{ },
                { }*/
            });
        }
    }
}
  

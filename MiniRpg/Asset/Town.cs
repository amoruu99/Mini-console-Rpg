using MiniRpg.DataFlow;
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
            { "1",new Guild("Lumina Guild", new[] {"Where adventurers gather to take a quest"})},
            {"2", new Blacksmith("Lumina Blacksmith", new[] {"Repair and Upgrade equipment"})},
            {"3", new Inn("Quiet Inn", new[] {"Save and Rest"})},
            {"4", new WestPointGate("West Point Gate", new[] {"Explore or Combat"})}
        });
        }
        /*World Lumina = new World(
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
            {"2", new Blacksmith("Lumina Blacksmith", new[] {"Repair and Upgrade equipment"})},
            {"3", new Inn("Quiet Inn", new[] {"Save and Rest"})},
            {"4", new WestPointGate("West Point Gate", new[] {"Explore or Combat"})}
        });*/
    }
}
  

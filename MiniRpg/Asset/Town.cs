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
        public static BaseLocation WhisperingWoods()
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
            },
            new Dictionary<string, BaseLocation>
            {
                {"1", new CombatZone("Search for monsters", new[] {"Fight"}) },
                {"2", new ExplorationZone("Forage and Gather Material", new[] {"Gather"}) }
            },
            new Dictionary<string, Monster>()
            

            );
        }

        public static BaseLocation AshenThicket()
        {
            return new World(
                "The Ashen Thicket",
                new[] {
                "[ Area: The Ashen Thicket ]",
                "",
                "The air here is thick and smells of burnt wood. The trees are dead,",
                "their twisted branches reaching out like skeletal hands.",
                "",
                "Gray ash falls from the sky like snow. You can hear the low, deep growls",
                "of shadow wolves circling in the mist. You should not let your guard down.",},
                new Dictionary<string, BaseLocation>
                {
                    {"1", new CombatZone("Hunt the shadow wolves", new [] {"Fight"}) },
                    {"2", new ExplorationZone("Search the ruined campsite", new[] {"Gather"}) }
                },
                new Dictionary<string, Monster>
                {
                    {"1",  },
                });
        }

        public static BaseLocation SunkenCrypt()
        {
            return new World(
                "The Sunken Crypt - Floor 1",
                new[] {
                "[ Area: The Sunken Crypt - Floor 1 ]",
                "",
                "The heavy stone doors slide shut behind you. The air is cold, damp,",
                "and smells of ancient decay. Water drips slowly from the ceiling.",
                "",
                "Torches flicker with pale blue fire along the walls, revealing the",
                "shuffling shadows of the undead waking up from their slumber."},
                new Dictionary<string, BaseLocation>
                {
                    {"1", new CombatZone("Advance into the darkness", new [] {"Fight"}) },
                    {"2", new ExplorationZone("Inspect the strange altar", new[] {"Gather"}) }
                });
        }

        public static BaseLocation ObsidianHollow()
        {
            return new World(
                "The Obsidian Hollow - Depths",
                new[] {
                "[ Area: The Obsidian Hollow - Depths ]",
                "",
                "The walls of this deep cavern are made of jagged, black glass.",
                "Pulsing red magic flows through the cracks in the stone like blood.",
                "",
                "This place is unnatural. The corrupted crystal golems that guard this",
                "area will crush anyone who is unprepared. Tread very carefully."},
                new Dictionary<string, BaseLocation>
                {
                    {"1", new CombatZone("Challenge the Crystal Golem", new [] {"Boss Fight"}) },
                    {"2", new ExplorationZone("Mine for rare magical shards", new[] {"Gather"}) }
                });
        }
    }
}
  

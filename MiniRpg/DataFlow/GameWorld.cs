using MiniRpg.Asset;
using MiniRpg.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace MiniRpg.DataFlow
{

    internal class Town : BaseLocation // class Town inherits from BaseLocation.
    {
        // logic for town
        private readonly Dictionary<string, BaseLocation> _subAreas;
        public Town(string name, string[] desc, Dictionary<string, BaseLocation> subAreas)
            : base(name, desc)
        {
            _subAreas = subAreas;
        }

        public override void Enter(Character player)
        {
            bool inTown = true;
            while (inTown)
            {
                Console.Clear();
                foreach (var line in Description)
                {
                    Console.WriteLine(line);
                    Thread.Sleep(250);
                    Console.ReadKey();
                }              

                Console.WriteLine("[Available Locations]");
                foreach (var entry in _subAreas)
                {
                    Console.WriteLine($"[{entry.Key}] {entry.Value.Name}");
                }

                string choice = Console.ReadLine()?.Trim() ?? "";
                if (choice == "0")
                {
                    inTown = false;
                }
                else if (_subAreas.TryGetValue(choice, out BaseLocation? selectedArea))
                {
                    selectedArea.Enter(player);
                }
            }
        }
    }
    internal class Guild : BaseLocation
    {
        // logic for Guild inside the town
        public Guild(string name, string[] desc)
            : base(name, desc)
        {
        }
        bool isInGuild = true;
        public override void Enter(Character player)
        {
            while (isInGuild)
            {
                foreach (var line in Description)
                    Console.WriteLine(line);

                
                Console.WriteLine("[Points of Interest]");
                Console.WriteLine("[1] Information Desk");
                Console.WriteLine("[2] Quest Board");
                Console.WriteLine("[3] Back to Town");
                Console.WriteLine("Where you wanna go?");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1":
                        // logic for information desk
                        Console.WriteLine("this is just a simple RPG\nPress any key to continue...");
                        Console.ReadKey();
                        break;
                    case "2":
                        // logic for quest board
                        Console.WriteLine("this is just a simple RPG\nPress any key to continue...");
                        Console.ReadKey();
                        break;
                    case "3":
                        // exit guild
                        isInGuild = false;
                        break;
                    default:
                        Console.WriteLine("Sorry, it is Officer only");
                        Console.ReadKey();
                        break;
                }
            }
        }

    }

    internal class Inn : BaseLocation
    {
        // logic for Inn inside the town
        public Inn(string name, string[] desc)
            : base(name, desc)
        {
        }
        bool isInInn = true;
        public override void Enter(Character player)
        {
            while (isInInn)
            {
                foreach (var line in Description)
                    Console.WriteLine(line);


                Console.WriteLine("[Points of Interest]");
                Console.WriteLine("[1] Information Desk");
                Console.WriteLine("[2] Quest Board");
                Console.WriteLine("[3] Back to Town");
                Console.WriteLine("Where you wanna go?");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1":
                        // logic for information desk
                        Console.WriteLine("this is just a simple RPG");
                        break;
                    case "2":
                        // logic for quest board
                        Console.WriteLine("this is just a simple RPG");
                        break;
                    case "3":
                        // exit guild
                        isInInn = false;
                        break;
                    default:
                        Console.WriteLine("Sorry, it is Officer only");
                        break;
                }
            }
        }

    }

    internal class WestPointGate : BaseLocation
    {
        // logic for West Point Gate
        public WestPointGate(string name, string[] desc)
            : base(name, desc)
        {            
        }

        bool isAtGate = true;
        public override void Enter(Character player)
        {
            while (isAtGate)
            {
                foreach (var line in Description)
                    Console.WriteLine(line);


                Console.WriteLine("[Points of Interest]");
                Console.WriteLine("[1] Whishpering Woods Forest");
                Console.WriteLine("[2] The Ashen Thicket");
                Console.WriteLine("[3] The Sunken Crypt - Floor 1");
                Console.WriteLine("[4] The Obsidian Hollow - Depths");
                Console.WriteLine("[5] Back to Town");
                Console.WriteLine("Where you wanna go?");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1":
                        //logic for forest enterance
                        BaseLocation forest = DungeonBuilder.WhisperingWoods();
                        forest.Enter(player);
                        break;
                    case "2":
                        BaseLocation ashen = DungeonBuilder.AshenThicket();
                        ashen.Enter(player);
                        break;
                    case "3":
                        BaseLocation sunken = DungeonBuilder.SunkenCrypt();
                        sunken.Enter(player);
                        break;
                    case "4":
                        BaseLocation hollow = DungeonBuilder.ObsidianHollow();
                        hollow.Enter(player);
                        break;
                    case "5":
                        // exit gate
                        isAtGate = false;
                        break;
                    default:
                        Console.WriteLine("Sorry, High level players only");
                        break;
                }
            }
        }
        
    }

    internal class World : BaseLocation
    {
        // logic for world area
        private readonly Dictionary<string, BaseLocation> _areas;
        private readonly Dictionary<string, Monster> _enemies;
        public World(string name, string[] desc, Dictionary<string, BaseLocation> areas, Dictionary<string, 
            Monster> enemies)
            : base(name, desc)
        {
            _areas = areas;
            _enemies = enemies;
        }

        public override void Enter(Character player)
        {
            bool isInWorld = true;
            while (isInWorld)
            {
                Console.Clear();
                foreach (var line in Description)
                Console.WriteLine(line);                

                Console.WriteLine("[Available Locations]");
                foreach (var area in _areas)
                {
                    Console.WriteLine($"[{area.Key}] {area.Value.Name}");
                }
                Console.WriteLine("[0] Return to West Point Gate");

                Console.WriteLine("Where would you like to go?");
                string choice = Console.ReadLine()?.Trim() ?? "";
                if (choice == "0")
                {
                    isInWorld = false;

                }
                else if (_areas.TryGetValue(choice, out BaseLocation? selectedArea))
                {
                    selectedArea.Enter(player); // Masuk ke area yang dipilih pemain
                }
            }
        }
    }

    internal class CombatZone : BaseLocation
    {
        // Logic for Combat zone
        // where players can fight for materials, herbs, or other resources for the future.
        public CombatZone(string name, string[] desc)
            :base(name, desc)
        {
            
        }

        bool isInCombatZone = true;
        public override void Enter(Character player)
        {
            int encounter = new Random().Next();
            bool lookAround = true;            
            
            while(isInCombatZone)
            {
                foreach (var line in Description)
                    Console.WriteLine(line);
                Console.WriteLine("[Actions]");
                Console.WriteLine("[1] Look Around");
                Console.WriteLine("[2] Return to West Point Gate");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1":
                        string[] loadings = { "Exploring", 
                        "Looking behind the tree", 
                        "listening to surrounding sounds", 
                        "searcing the area"};

                        while (lookAround)
                        {
                            foreach (var loading in loadings)
                            {
                                Console.Write(loading);
                                Thread.Sleep(1000);
                                Console.Write("\r" + new string(' ', loading.Length) + "\r");
                            }
                            if (encounter % 2 == 0)
                            {
                                Console.Clear();
                                BattleManager battle = new BattleManager(player);
                                battle.Encounter();
                                continue;
                            }
                        }
                        break;
                    case "2":
                        // exit combat zone
                        isInCombatZone = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

            }
        }
    }
    
    internal class ExplorationZone : BaseLocation
    // Logic for exploration zone
    // where players can gather materials, herbs, or other resources for the future.
    {
        public ExplorationZone(string name, string[] desc)
            : base(name, desc)
        {
        }
        bool isInExplorationZone = true;
        public override void Enter(Character player)
        {
            int encounter = new Random().Next();
            bool lookAround = true;

            while (isInExplorationZone)
            {
                foreach (var line in Description)
                    Console.WriteLine(line);
                Console.WriteLine("[Actions]");
                Console.WriteLine("[1] Look Around");
                Console.WriteLine("[2] Return to West Point Gate");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1":
                        string[] loadings = { "Exploring",
                        "Scanning area",
                        "Opening bushes",
                        "Digging a herb"};

                        while (lookAround)
                        {
                            if (Console.ReadKey().Key == ConsoleKey.Escape)
                            {
                                lookAround = false;
                                foreach (var loading in loadings)
                                {
                                    Console.Write(loading);
                                    Thread.Sleep(1000);
                                    Console.Write("\r" + new string(' ', loading.Length) + "\r");
                                }
                                if (encounter % 2 == 0)
                                {
                                    // Logic finding materials or herbs
                                    continue;
                                }
                            }                            
                        }
                        Console.ReadKey();
                        break;
                    case "2":
                        // exit combat zone
                        isInExplorationZone = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}



/*public void ForestEnterance()
{
    // Forest 1: Beginner Area (For Entry Level)
    string name = "Whishpering Woods Forest";

    string[] whisperingWoodsDesc = 
    {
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
    };
    foreach (string whisperingWood in whisperingWoodsDesc)
    {
        Console.WriteLine(whisperingWood);
        Thread.Sleep(1000);
    }
    Console.ReadKey();

// Forest 2: Intermediate Area (Darker and More Dangerous)
    string[] ashenThicketDesc = 
    {
        "[ Area: The Ashen Thicket ]",
        "",
        "The air here is thick and smells of burnt wood. The trees are dead,",
        "their twisted branches reaching out like skeletal hands.",
        "",
        "Gray ash falls from the sky like snow. You can hear the low, deep growls",
        "of shadow wolves circling in the mist. You should not let your guard down.",
        "",
        "[ Actions ]",
        "[1] Hunt the shadow wolves (Fight)",
        "[2] Search the ruined campsite (Explore)",
        "[3] Retreat to safety"
    };
    foreach (string ashenThicket in ashenThicketDesc)
    {
        Console.WriteLine(ashenThicket);
        Thread.Sleep(1000);
    }
    Console.ReadKey();
}

public void DungeonEnterance()
{
    string name = "The Sunken Crypt - Floor 1";
    // Dungeon 1: Beginner Crypt (Clasic Dungeon)
    string[] sunkenCryptDesc = 
    {
        "[ Area: The Sunken Crypt - Floor 1 ]",
        "",
        "The heavy stone doors slide shut behind you. The air is cold, damp,",
        "and smells of ancient decay. Water drips slowly from the ceiling.",
        "",
        "Torches flicker with pale blue fire along the walls, revealing the",
        "shuffling shadows of the undead waking up from their slumber.",
        "",
        "[ Actions ]",
        "[1] Advance into the darkness (Fight)",
        "[2] Inspect the strange altar (Explore)",
        "[3] Escape back to the surface"
    };

    // Dungeon 2: Hard Dungeon (Magical and deadly)
    string[] obsidianHollowDesc = 
    {
        "[ Area: The Obsidian Hollow - Depths ]",
        "",
        "The walls of this deep cavern are made of jagged, black glass.",
        "Pulsing red magic flows through the cracks in the stone like blood.",
        "",
        "This place is unnatural. The corrupted crystal golems that guard this",
        "area will crush anyone who is unprepared. Tread very carefully.",
        "",
        "[ Actions ]",
        "[1] Challenge the Crystal Golem (Boss Fight)",
        "[2] Mine for rare magical shards (Gather)",
        "[3] Run away before it sees you"
    };
}*/

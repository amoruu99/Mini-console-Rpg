using MiniRpg.Asset;
using MiniRpg.DataFlow;
using MiniRpg.Entity;

namespace MiniRpg.Asset
{    
    public class GameFlow
    {
        public void StartGame()
        {
            bool gameRunning = true;            
            while (gameRunning)
            {
                Console.WriteLine("Welcome to Mini RPG Console Game");
                Console.ReadKey();
                Console.Clear();
                MainMenu mainMenu = new MainMenu();
                GameTime gameTime = new GameTime();
                
                bool isExit = mainMenu.Menu();
                if (isExit)
                {
                    gameRunning = false;
                    break;
                }       
                Console.Clear();
                Character player = mainMenu.player;
                Character.ShowStatus(player);
                /*gameTime.Prolog();*/
                Town town = WorldBuilder.GetTownOfLumina();
                town.Enter(player);
            }
        }
    }
}


/*GameFlow
│
├── MainMenu
│
├── New Game
│   │
│   ├── CharacterCreation
│   │
│   └── Prologue
│       │
│       ├── World asal
│       ├── Isekai
│       └── Dunia baru
│
├── Gameplay
│   │
│   ├── Town
│   ├── Adventurer Guild
│   ├── Quest
│   ├── Exploration
│   └── Encounter
│
└── Battle
    └── BattleManager*/
using MiniRpg.Asset;
using MiniRpg.DataFlow;
using MiniRpg.Entity;

namespace MiniRpg.Asset
{    
    public class GameFlow
    {        
        bool gameRunning = true;
        bool isInMenu = true;          
        public void StartGame()
        {
            while (gameRunning)
            {
                MainMenu mainMenu = new MainMenu();
                GameTime gameTime = new GameTime();                
                while (isInMenu)
                {                    
                    Console.WriteLine("Welcome to Mini RPG Console Game");
                    Console.ReadKey();
                    Console.Clear();
                    mainMenu.Menu();
                    var isExit = mainMenu.Menu();
                    if (isExit)
                    {
                        gameRunning = false;
                        break;
                    }

                    Console.ReadKey();
                    Console.Clear();

                    Character player = mainMenu.player;
                    Character.ShowStatus(player);
                    Console.ReadKey();

                    gameTime.Prolog();
                    isInMenu = false;
                }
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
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
                Console.WriteLine("Welcome to Mini RPG Console Game");
                Console.ReadKey();
                Console.Clear();
                MainMenu mainMenu = new MainMenu();
                GameTime gameTime = new GameTime();                
                while (isInMenu)
                {                    
                    bool isExit = mainMenu.Menu();
                    if (isExit)
                    {
                        gameRunning = false;
                        break;
                    }

                    if (mainMenu.player is null)
                    {
                        continue;
                    }

                    Character player = mainMenu.player;
                    Character.ShowStatus(player);
                    isInMenu = false;
                }
                gameTime.Prolog();
                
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
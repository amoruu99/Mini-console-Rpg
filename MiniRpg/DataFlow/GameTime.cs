using MiniRpg.Asset;
using MiniRpg.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniRpg.DataFlow
{
    internal class GameTime
    {        
        public void Prolog()
        {
            string[] prologLines =
            {
            "You wake up beneath a strange sky, with no memory of how you arrived.",
            "The world around you is unfamiliar. Even the air feels different.",
            "You soon realize that this is not the world you once knew.",
            "You have no answers, no allies, and no way back home.",
            "But a nearby town offers one thing you desperately need: a chance to start over.",
            "You decide to become an adventurer. Perhaps, " +
            "somewhere along the way, you will discover who you truly are.",
            "You take a deep breath, and walk towards the closeby town",
            "You enter the Town of Lumina"
        };

            foreach (string lines in prologLines)
            {
                foreach (char c in lines)
                {
                    Console.Write(c);
                    Thread.Sleep(50);
                }
                Console.WriteLine();
                Console.ReadKey();
                Thread.Sleep(1000);
            }
        }        
    }    
}

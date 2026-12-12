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
        Random random = new Random();
        int rnd = random.Next();
        Console.WriteLine(rnd);
        /*while (true)
        {
            string[] loadings = { "Exploring",
                        "Looking behind the tree",
                        "listening to surrounding sounds",
                        "searcing the area"};
            foreach (var loading in loadings)
            {
                Console.Write(loading);
                Thread.Sleep(1000);
                Console.Write("\r" + new string (' ', loading.Length) + "\r");

            }
        }*/
        

    }
}



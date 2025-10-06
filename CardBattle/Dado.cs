using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardBattle
{
    //Dado hyper mega y super mamamlon By: Ashby 
    public class Dado
    {
        public Dado() { 
        }

        public int TirarDado()
        {
            Random rand = new Random();

            int Num = rand.Next(1, 7);

            return Num;
        }
    }
}

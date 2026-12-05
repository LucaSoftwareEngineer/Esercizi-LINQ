using Esercizi_LINQ.Singleton;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.LivelloBase
{
    /*
        esercizio: elencare gli studenti con media maggiore di 27
     */
    public class MaggioreDi27
    {
        public MaggioreDi27() {
            var studenti = StudentiSingleton.GetSingleton().GetStudenti()
                .Where(s => s.Media > 27);

            foreach (var s in studenti) { 
                Console.WriteLine(s);
            }
        }
    }
}

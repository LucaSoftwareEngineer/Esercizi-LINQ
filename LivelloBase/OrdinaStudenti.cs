using Esercizi_LINQ.Singleton;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.LivelloBase
{
    //esercizio: ordina gli studenti per corso (crescente) e, a parità di corso, per media decrescente.
    public class OrdinaStudenti
    {
        public OrdinaStudenti()
        {
            var studenti = StudentiSingleton.GetSingleton().GetStudenti()
                .OrderBy(s => s.Corso)
                .ThenByDescending(s => s.Media);

            foreach (var s in studenti) { 
                Console.WriteLine(s);
            }
        }
    }
}

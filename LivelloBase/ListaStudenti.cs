using Esercizi_LINQ.Singleton;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.LivelloBase
{
    public class ListaStudenti
    {
        public ListaStudenti() {
            var studenti = StudentiSingleton.GetSingleton().GetStudenti()
                .Select(s => s.Nome);

            foreach (var s in studenti) {
                Console.WriteLine(s);
            }
        }
    }
}

using Esercizi_LINQ.Records;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.Singleton
{
    public class VotiSingleton
    {
        private static VotiSingleton instance = null;

        private List<Voto> voti = new List<Voto>
        {
            new(1, "Algoritmi", 30), new(1, "Basi di dati", 27),
            new(2, "Analisi", 22),   new(2, "Algebra", 26),
            new(3, "Algoritmi", 30), new(3, "Basi di dati", 28),
            new(4, "Meccanica", 25),
            new(5, "Analisi", 28),   new(5, "Algebra", 27),
            new(7, "Meccanica", 30), new(7, "Ottica", 30),
        };

        public static VotiSingleton GetSingleton() {
            if (instance == null)
                instance = new VotiSingleton();
            return instance;
        }

        public List<Voto> GetVoti()
        {
            return this.voti;
        }
    }
}

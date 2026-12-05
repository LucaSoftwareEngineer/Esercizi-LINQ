using Esercizi_LINQ.Records;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.Singleton
{
    public class CorsiSingleton
    {
        private static CorsiSingleton instance = null;

        private List<Corso> corsi = new List<Corso>
        {
            new("Informatica", "Rossi"),
            new("Matematica", "Bianchi"),
            new("Fisica", "Verdi"),
            new("Chimica", "Neri"),
        };

        public static CorsiSingleton GetSingleton()
        {
            if (instance == null)
                instance = new CorsiSingleton();
            return instance;
        }

        public List<Corso> GetCorsi() {
            return this.corsi;
        }
    }
}

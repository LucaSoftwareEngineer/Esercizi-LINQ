using Esercizi_LINQ.Records;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.Singleton
{
    public class StudentiSingleton
    {
        private static StudentiSingleton instance = null;

        private List<Studente> studenti = new List<Studente>
        {
            new(1, "Anna", 21, "Informatica", 28.5),
            new(2, "Marco", 23, "Matematica", 24.0),
            new(3, "Giulia", 22, "Informatica", 29.1),
            new(4, "Luca", 25, "Fisica", 26.3),
            new(5, "Sara", 20, "Matematica", 27.8),
            new(6, "Paolo", 24, "Informatica", 22.4),
            new(7, "Elena", 22, "Fisica", 30.0),
        };

        public static StudentiSingleton GetSingleton()
        {
            if (instance == null)
                instance = new StudentiSingleton();
            return instance;
        }

        public List<Studente> GetStudenti()
        {
            return this.studenti;
        }
    }
}

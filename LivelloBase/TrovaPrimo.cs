using Esercizi_LINQ.Singleton;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.LivelloBase
{
    //esercizio: trova il primo studente di Fisica.
    //Poi prova a cercare uno studente di "Chimica" con First e con FirstOrDefault e osserva la differenza.
    //Infine usa Single su un criterio che restituisce più risultati e vedi cosa succede.
    public class TrovaPrimo
    {
        public TrovaPrimo() { 
            var studenti = StudentiSingleton.GetSingleton().GetStudenti();
            var stuFis = studenti.First(s => s.Corso == "Fisica"); //se non trova nulla alza eccezione

            Console.WriteLine(stuFis);

            var stuChi = studenti.FirstOrDefault(s => s.Corso == "Chimica"); //se non trova nulla restituisce null

            Console.WriteLine(stuChi);
        }
    }
}

using Esercizi_LINQ.Singleton;
using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ.LivelloBase
{
    //esercizio: verifica
    //(a) se esiste almeno uno studente con media 30,
    //(b) se tutti gli studenti sono maggiorenni,
    //(c) se la lista dei nomi contiene "Sara".
    public class VerificaStudenti
    {
        public VerificaStudenti()
        {
            var studenti = StudentiSingleton.GetSingleton().GetStudenti();
            bool almenoUnTrenta = studenti.Any(s => s.Media == 30);

            Console.WriteLine(almenoUnTrenta);

            bool tuttiMaggiorenni = studenti.All(s => s.Eta >= 18);

            Console.WriteLine(tuttiMaggiorenni);

            bool existSara = studenti.Exists(s => s.Nome == "Sara");

            Console.WriteLine(existSara);

            bool containSara = studenti.Select(s => s.Nome).Contains("Sara");
            Console.WriteLine(containSara);
        }
    }
}

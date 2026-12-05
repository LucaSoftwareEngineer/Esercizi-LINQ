using System;
using System.Collections.Generic;
using System.Text;

namespace Esercizi_LINQ
{
    public class Gioco
    {
        public string Titolo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"{Titolo} - {Tipo}";
        }
    }
}

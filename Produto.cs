using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_04._12._25
{
    public class Produto
    {
        public string nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public double valorTotal()
        {
            return Preco * Quantidade;
        }
    }
}
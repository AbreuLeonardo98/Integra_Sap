using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TI_Palm.Classes
{
    internal class Produto
    {
        public string Material { get; set; }
        public double Quantidade { get; set; }
        public double PrecoTabela { get; set; }
        public double PrecoUnitario { get; set; }
        public double Desconto { get; set; }
        public string Descricao { get; set; }
        public string itemvenda { get; set; }
    }
}

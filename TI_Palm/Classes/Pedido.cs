using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TI_Palm.Classes
{
    internal class Pedido
    {
        public string Cliente { get; set; }
        public string Razao { get; set; }
        public string Cidade { get; set; }
        public string NrPedido { get; set; }
        public DateTime Inclusao { get; set; }
        public double Valor { get; set; }
        public string Vendedor { get; set; }
        public string PlanoPag { get; set; }
        public string Tipo { get; set; }
        public string Obs { get; set; }
        public string Status { get; set; }
        public int SlpCode { get; set; }
        public string TpPedido { get; set; }
        public string HrInicio { get; set; }
        public string HrTermino { get; set; }
        public string BloqComercial { get; set; }


    }
}

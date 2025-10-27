using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Entidades.Ventas.Credito
{
    public class EstadoCredito
    {
        public int Id_Estado { get; set; }
        public string Nombre { get; set; }
        public ICollection<Credito> Creditos { get; set; }
        public EstadoCredito()
        {
            Creditos = new HashSet<Credito>();
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeluqueriaElCojo.Modelos
{
    public interface IFacturable
    {
        decimal CalcularPrecio();
        string GenerarLineaRecibo();
    }

    public class Servicio : IFacturable
    {
        public string Nombre { get; set; }
        public decimal PrecioBase { get; set; }
        public int DuracionMinutos { get; set; }

        public Servicio(string nombre, decimal precio, int duracion)
        {
            Nombre = nombre;
            PrecioBase = precio;
            DuracionMinutos = duracion;
        }

        public virtual decimal CalcularPrecio() { return PrecioBase; }

        public virtual string GenerarLineaRecibo()
        {
            return string.Format("{0,-20} RD${1:N0}", Nombre, CalcularPrecio());
        }
    }
    public class CorteNormal : Servicio
    {
        public CorteNormal() : base("Corte Normal", 200, 20) { }
    }
    public class Degradado : Servicio
    {
        public int NivelComplejidad { get; set; }

        public Degradado(int nivel) : base("Degradado", 200, 35)
        {
            NivelComplejidad = nivel;
        }
        public Degradado() : this(1) { }

        public override decimal CalcularPrecio()
        {
            return PrecioBase + (NivelComplejidad * 50);
        }

        public override string GenerarLineaRecibo()
        {
            string txt = "Degradado (Nv." + NivelComplejidad + ")";
            return string.Format("{0,-20} RD${1:N0}", txt, CalcularPrecio());
        }
    }
    public class Afeitado : Servicio
    {
        public bool ConToalla { get; set; }

        public Afeitado(bool conToalla) : base("Afeitado", 150, 15)
        {
            ConToalla = conToalla;
        }
        public Afeitado() : this(false) { }

        public override decimal CalcularPrecio()
        {
            if (ConToalla) return PrecioBase + 50;
            return PrecioBase;
        }

        public override string GenerarLineaRecibo()
        {
            string txt = ConToalla ? "Afeitado + Toalla" : "Afeitado";
            return string.Format("{0,-20} RD${1:N0}", txt, CalcularPrecio());
        }
    }
    public class CorteCejas : Servicio
    {
        public CorteCejas() : base("Corte de Cejas", 75, 10) { }
    }
    public class ComboCompleto : Servicio
    {
        public ComboCompleto() : base("Combo Completo", 500, 60) { }
        public override decimal CalcularPrecio() { return 500; }
        public override string GenerarLineaRecibo()
        {
            return string.Format("{0,-20} RD${1:N0}", "* COMBO *", 500);
        }
    }
}

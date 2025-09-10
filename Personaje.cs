using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    public abstract class Personaje : Entidad
    {
        protected int daño;

        protected Personaje(int vida, int daño) : base(vida)
        {
            this.daño = daño;
        }

        public abstract int ObtenerDaño();
    }
}
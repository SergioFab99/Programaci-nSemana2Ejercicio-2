using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    public abstract class Enemigo : Personaje
    {
        protected Enemigo(int vida, int daño) : base(vida, daño)
        {
        }

        public abstract bool TieneBalas();
        public abstract void Disparar();
    }
}
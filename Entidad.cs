using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    public abstract class Entidad
    {
        protected int vida;

        public int Vida
        {
            get => vida;
            set => vida = value < 0 ? 0 : value;
        }

        protected Entidad(int vida)
        {
            this.vida = vida;
        }

        public abstract bool EstaVivo();

        public virtual void RecibirDaño(int cantidad)
        {
            if (cantidad < 0) cantidad = 0;
            vida -= cantidad;
            if (vida < 0) vida = 0;
        }
    }
}
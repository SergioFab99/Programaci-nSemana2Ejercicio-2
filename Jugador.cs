using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    public class Jugador : Personaje
    {
        public Jugador(int vida, int daño) : base(vida, daño)
        {
            if (vida > 100 || daño > 100)
                throw new ArgumentException("La vida y el daño no pueden superar 100.");
        }

        public override bool EstaVivo()
        {
            return vida > 0;
        }

        public override int ObtenerDaño()
        {
            return daño;
        }
    }
}
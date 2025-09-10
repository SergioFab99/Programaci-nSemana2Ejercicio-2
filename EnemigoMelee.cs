using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    public class EnemigoMelee : Enemigo
    {
        public EnemigoMelee(int vida, int daño) : base(vida, daño)
        {
        }

        public override bool EstaVivo()
        {
            return vida > 0;
        }

        public override int ObtenerDaño()
        {
            return daño;
        }

        public override bool TieneBalas()
        {
            return true;
        }

        public override void Disparar()
        {
          
        }
    }
}
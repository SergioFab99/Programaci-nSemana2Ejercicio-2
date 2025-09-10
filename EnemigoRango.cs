using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    public class EnemigoRango : Enemigo
    {
        private int balas;

        public EnemigoRango(int vida, int daño, int balas) : base(vida, daño)
        {
            this.balas = balas;
        }

        public override bool EstaVivo()
        {
            return vida > 0;
        }

        public override int ObtenerDaño()
        {
            return balas > 0 ? daño : 0;
        }

        public override bool TieneBalas()
        {
            return balas > 0;
        }

        public override void Disparar()
        {
            if (balas > 0)
                balas--;
        }
    }
}
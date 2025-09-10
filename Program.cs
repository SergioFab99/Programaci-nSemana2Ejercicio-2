using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Ingrese la vida del jugador (máximo 100): ");
                int vidaJugador = int.Parse(Console.ReadLine());
                Console.Write("Ingrese el daño del jugador (máximo 100): ");
                int dañoJugador = int.Parse(Console.ReadLine());

                Jugador jugador = new Jugador(vidaJugador, dañoJugador);

                Enemigo[] enemigos = new Enemigo[]
                {
                    new EnemigoMelee(80, 20),
                    new EnemigoMelee(60, 15),
                    new EnemigoRango(70, 25, 3),
                    new EnemigoRango(90, 18, 2)
                };

                Juego juego = new Juego(jugador, enemigos);
                juego.IniciarJuego();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
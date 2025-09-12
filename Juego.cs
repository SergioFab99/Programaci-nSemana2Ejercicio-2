using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaciónSemana2Ejercicio2
{
    public class Juego
    {
        private Jugador jugador;
        private List<Enemigo> enemigos;

        public Juego(Jugador jugador, Enemigo[] enemigos)
        {
            this.jugador = jugador;
            this.enemigos = new List<Enemigo>(enemigos);
        }

        public void IniciarJuego()
        {
            Console.WriteLine("¡Bienvenido al juego de turnos!");
            Console.WriteLine("El juego comienza...");

            while (jugador.EstaVivo())
            {
                if (TodosLosEnemigosMuertos())
                {
                    Console.WriteLine("¡Victoria! Has derrotado a todos los enemigos.");
                    break;
                }

                MostrarEnemigos();
                int opcion = PedirSeleccionEnemigo();

                if (opcion == -1) continue;

                if (opcion >= enemigos.Count || !enemigos[opcion].EstaVivo())
                {
                    Console.WriteLine("No puedes atacar a un enemigo muerto.");
                    continue;
                }

                
                int dañoJugador = jugador.ObtenerDaño();
                enemigos[opcion].RecibirDaño(dañoJugador);
                Console.WriteLine($"El jugador ataca con {dañoJugador} de daño.");

                if (!enemigos[opcion].EstaVivo())
                {
                    Console.WriteLine("¡Has derrotado a un enemigo!");
                }

                
                Enemigo enemigoAtacante = ObtenerSiguienteEnemigoVivo();
                if (enemigoAtacante != null)
                {
                    int dañoEnemigo = enemigoAtacante.ObtenerDaño();
                    if (dañoEnemigo > 0)
                    {
                        jugador.RecibirDaño(dañoEnemigo);
                        Console.WriteLine($"El enemigo ataca con {dañoEnemigo} de daño.");
                    }
                }

                if (!jugador.EstaVivo())
                {
                    Console.WriteLine("¡Derrota! El jugador ha sido derrotado.");
                    break;
                }
            }
        }

        private bool TodosLosEnemigosMuertos()
        {
            for (int i = 0; i < enemigos.Count; i++)
            {
                if (enemigos[i].EstaVivo())
                {
                    return false;
                }
            }
            return true;
        }


        private void MostrarEnemigos()
        {
            Console.WriteLine("\n Enemigos ");
            for (int i = 0; i < enemigos.Count; i++)
            {
                if (enemigos[i].EstaVivo())
                {
                    string tipo = enemigos[i] is EnemigoRango ? "Rango" : "Melee";
                    string info = "";
                    if (enemigos[i] is EnemigoRango rango)
                    {
                        info = $"Balas: {(rango.TieneBalas() ? "Sí" : "No")}";
                    }

                    Console.WriteLine($"{i + 1}. Enemigo {tipo} - Vida: {enemigos[i].Vida}, Daño: {enemigos[i].ObtenerDaño()} {info}");
                }
            }
        }

        private int PedirSeleccionEnemigo()
        {
            Console.Write("\nSelecciona un enemigo para atacar (número): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int seleccion))
            {
                if (seleccion >= 1 && seleccion <= enemigos.Count)
                {
                    return seleccion - 1;
                }
            }
            Console.WriteLine("Selección inválida.");
            return -1;
        }

        private Enemigo ObtenerSiguienteEnemigoVivo()
        {
            int total = enemigos.Count;
            int intentos = 0;

            while (intentos < total)
            {
                int indice = (intentos % total);
                Enemigo e = enemigos[indice];
                if (e.EstaVivo())
                    return e;
                intentos++;
            }

            return null;
        }
    }
}
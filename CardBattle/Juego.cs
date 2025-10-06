using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CardBattle
{
    public class Juego
    {
        public Jugador Jugador1 { get; private set; }
        public Jugador Jugador2 { get; private set; }

        Dado dado = new Dado();
        public int rondas = 0;
        public int puntosJ2;

        public Juego(string nombreJugador1, string nombreJugador2)
        {
            // Generar colecciones usando el GeneradorCartas proporcionado
            var criaturas = GeneradorCartas.GenerarCriaturas(30);
            var cristales = GeneradorCartas.GenerarCristales(15);

            

            Jugador1 = new Jugador(nombreJugador1, criaturas, cristales);
            Jugador2 = new Jugador(nombreJugador2, criaturas, cristales);

        }

        public void IniciarPresentacion()
        {
            Console.WriteLine("🎮 === JUEGO DE CARTAS ELEMENTALES === 🎮\n");

            // Mostrar información de ambos jugadores
            Jugador1.MostrarInformacion();
            Jugador2.MostrarInformacion();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // Mostrar mazos iniciales
            Jugador1.MostrarMazoActual();
            Jugador2.MostrarMazoActual();

            

          
        }

        //Aqui estara la batalla
        public void Batalla()
        {
            

            Console.WriteLine("\n⚔️ === SIMULACIÓN DE BATALLA === ⚔️");
            Console.WriteLine("");
            while(rondas <= 4 )
            {
                Console.WriteLine($"\n === Ronda {rondas + 1} ===");
                Ronda();
            }
            Console.WriteLine("=== FIN DEL JUEGO ===");
            if(Jugador1.puntos > Jugador2.puntos)
            {
                Console.WriteLine($"{Jugador1.Nombre} ES EL GANADOR!");
            }
            else
            {
                if (Jugador2.puntos > Jugador1.puntos)
                {
                    Console.WriteLine($"{Jugador2.Nombre} ES EL GANADOR!");
                }
                else
                {
                    Console.WriteLine($"EMPATE ENTRE {Jugador1.Nombre} & {Jugador2.Nombre}");
                }
            }
        }

        public int Ronda() {
            Jugador1.ataque_total = 0; Jugador1.defensa_total = 0;
            Jugador2.ataque_total = 0; Jugador2.defensa_total = 0;
            Console.WriteLine($"== Turno de {Jugador1.Nombre} ==");
            Turno(Jugador1, rondas);
            Console.WriteLine($"== Turno de {Jugador2.Nombre} ==");
            Turno(Jugador2, rondas);
            Console.WriteLine("==Comparando puntos==");
            Console.WriteLine($"{Jugador1.Nombre}:" +
                $"\n{Jugador1.MazoPropioCriatura[rondas].Nombre} - ATK {Jugador1.ataque_total} & DEF {Jugador1.defensa_total}");
            Console.WriteLine("------------------");
            Console.WriteLine($"{Jugador2.Nombre}:" +
                $"\n{Jugador2.MazoPropioCriatura[rondas].Nombre} - ATK {Jugador2.ataque_total} & DEF {Jugador2.defensa_total}");
            Console.WriteLine("------------------");
            if (Jugador1.defensa_total == 0 && Jugador2.defensa_total == 0)
                Console.WriteLine($"== Nadie recibe el punto... ==");
            else
            {
                if (Jugador1.ataque_total >= Jugador2.ataque_total)
                {
                    if (Jugador1.defensa_total > Jugador2.defensa_total)
                    {
                        Console.WriteLine($"== Punto para {Jugador1.Nombre}! ==");
                        Jugador1.puntos += 1;
                    }
                    else
                    {
                        if (Jugador2.defensa_total >= Jugador1.defensa_total)
                        {
                            Console.WriteLine($"== Empate! {Jugador1.Nombre} y {Jugador2.Nombre} reciben un punto ==");
                            Jugador1.puntos += 1;
                            Jugador2.puntos += 1;
                        }
                    }

                }
                else
                {
                    if (Jugador2.ataque_total >= Jugador1.ataque_total)
                    {
                        if (Jugador2.defensa_total > Jugador1.defensa_total)
                        {
                            Console.WriteLine($"== Punto para {Jugador2.Nombre}! ==");
                            Jugador2.puntos += 1;
                        }
                        else
                        {
                            if (Jugador2.defensa_total >= Jugador1.defensa_total)
                            {
                                Console.WriteLine($"== Empate! {Jugador1.Nombre} y {Jugador2.Nombre} reciben un punto ==");
                                Jugador1.puntos += 1;
                                Jugador2.puntos += 1;
                            }
                        }

                    }
                }
            }
           
            Console.WriteLine("RESUMEN===========================");
            Console.WriteLine($"{Jugador1.Nombre}: {Jugador1.puntos} punto(s) total");
            Console.WriteLine($"{Jugador2.Nombre}: {Jugador2.puntos} punto(s) total");
            Console.ReadKey();
            Console.Clear();

            return ++rondas;
        }

        public bool Turno(Jugador jugadorActual, int i){

            Console.WriteLine($"La carta seleccionada es:" +
                $"\n{jugadorActual.MazoPropioCriatura[i].Nombre} de nivel {jugadorActual.MazoPropioCriatura[i].NivelEvolucion}" +
                $"\nsu ataque es de {jugadorActual.MazoPropioCriatura[i].Ataque} y defensa de {jugadorActual.MazoPropioCriatura[i].Defensa}");
            Console.WriteLine("Presiona para lanzar el dado...");
            Console.ReadKey();


            //Tirar dado para verificar si puede seguir
            int tiro_dado = dado.TirarDado();
            //Si el numero de nivel es menor que el dado, termina su turno
            if (jugadorActual.MazoPropioCriatura[i].NivelEvolucion <= tiro_dado)
            {
                Console.WriteLine($"El resultado del dado es: {tiro_dado}, podemos continuar!");
                Console.WriteLine($"Presiona para volver a lanzar el dado...");
                Console.ReadKey();
                //Tirar dado para verificar si se puede usar cristal
                int dadoElemento = dado.TirarDado();
                if (dadoElemento == 6)
                    dadoElemento = 1;

                Console.WriteLine($"El resultado del dado es {dadoElemento}");

                checarCristal(jugadorActual.MazoPropioCriatura[i], jugadorActual.MazoPropioCristales[dadoElemento-1], jugadorActual);
                Console.WriteLine("== FIN DEL TURNO==");
                Console.WriteLine();

                //Aqui la carta se copia hasta la ultima posicion y luego se borra donde estaba anteriormente
                jugadorActual.MazoPropioCristales.Add(jugadorActual.MazoPropioCristales[i]);
                jugadorActual.MazoPropioCristales.RemoveAt(i);

                Console.ReadKey();
                Console.Clear();
                return true;
                
            }

            //Si NO se logró conseguir el mismo nivel del dado
            Console.WriteLine($"El resultado del dado es: {tiro_dado}, desafortunadamente no puedes continuar.");
            jugadorActual.ataque_total = jugadorActual.MazoPropioCriatura[i].Ataque;
            Console.WriteLine($"Ataque total: {jugadorActual.ataque_total}");
            Console.WriteLine("-----------------");
            jugadorActual.defensa_total = jugadorActual.MazoPropioCriatura[i].Defensa;
            Console.WriteLine($"Defensa total: {jugadorActual.defensa_total}");
            Console.WriteLine("== FIN DEL TURNO==");
            Console.WriteLine();
            Console.ReadKey();
            Console.Clear();
            return false;


        }

        //Pasandolo a otro metodo para no tener mucha sintaxis
        //Se pasan las barajas y el jugados para checar y cambiar el ataque y defensa total
        public void checarCristal(CartaCriatura criatura, CristalElemental cristal, Jugador j)
        {
            Console.WriteLine($"El cristal seleccionado es un cristal de tipo {cristal.Tipo}," +
                   $"\ncon ataque de {cristal.Ataque} y defensa de {cristal.Defensa}");
            if (criatura.Tipo.Equals(cristal.Tipo) || criatura.Tipo.Equals(TipoElemento.Especial) || cristal.Tipo.Equals(TipoElemento.Especial))
            {
                Console.WriteLine("¡Excelente! Aumentando ataque y defensa....");
                Console.WriteLine("");

                j.ataque_total = criatura.Ataque + cristal.Ataque;
                Console.WriteLine($"{criatura.Nombre}: ATK {criatura.Ataque} + ATK {cristal.Ataque} de cristal");
                Console.WriteLine($"Ataque total: {j.ataque_total}");
                Console.WriteLine("-----------------");

                j.defensa_total = criatura.Defensa + cristal.Defensa;
                Console.WriteLine($"{criatura.Nombre}: DEF {criatura.Defensa} + DEF {cristal.Defensa} de cristal");
                Console.WriteLine($"Defensa total: {j.defensa_total}");

            }
            else
            {
                Console.WriteLine($"La criatura '{criatura.Nombre}' no es compatible con el cristal de tipo {cristal.Tipo}. Las estadisticas se mantienen igual..");
                j.ataque_total = criatura.Ataque;
                Console.WriteLine($"Ataque total: {j.ataque_total}");
                Console.WriteLine("-----------------");
                j.defensa_total = criatura.Defensa;
                Console.WriteLine($"Defensa total: {j.defensa_total}");
            }
                
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardBattle
{
    public enum TipoElemento
    {
        Tierra,
        Fuego,
        Aire,
        Agua,
        Especial
    }

    public abstract class Carta
    {
        public TipoElemento Tipo { get; set; }
        public int Ataque { get; set; }
        public int Defensa { get; set; }
    }

    public static class GeneradorCartas
    {
        private static Random rng = new Random();

        private static string[] nombresBase =
        { "Sayayin", "Terranator", "Transformer", "Power Ranger", "Caballero del Zodiaco" };

        // Tabla de rangos por nivel de evolución
        private static readonly (int atkMin, int atkMax, int defMin, int defMax)[] RangosNivel =
        {
        (3, 4, 3, 4),   // Nivel 1
        (5, 6, 5, 6),   // Nivel 2
        (7, 8, 7, 8),   // Nivel 3
        (9, 9, 10, 10), // Nivel 4
        (11, 11, 12, 12), // Nivel 5
        (15, 15, 15, 15)  // Nivel 6
    };

        public static List<CartaCriatura> GenerarCriaturas(int cantidad)
        {
            var lista = new List<CartaCriatura>();

            for (int i = 0; i < cantidad; i++)
            {
                int nivel = rng.Next(1, 7); // 1 a 6
                var rango = RangosNivel[nivel - 1];
                var tipo = (TipoElemento)rng.Next(Enum.GetValues(typeof(TipoElemento)).Length);

                var criatura = new CartaCriatura
                {
                    Nombre = $"{nombresBase[rng.Next(nombresBase.Length)]} de {tipo}",
                    Tipo = tipo,
                    NivelEvolucion = nivel,
                    Ataque = rng.Next(rango.atkMin, rango.atkMax + 1),
                    Defensa = rng.Next(rango.defMin, rango.defMax + 1)
                };

                lista.Add(criatura);
            }

            return lista;
        }

        public static List<CristalElemental> GenerarCristales(int cantidad)
        {
            var lista = new List<CristalElemental>();

            for (int i = 0; i < cantidad; i++)
            {
                var tipo = (TipoElemento)rng.Next(Enum.GetValues(typeof(TipoElemento)).Length);
                var cristal = new CristalElemental
                {
                    Tipo = tipo,
                    Ataque = rng.Next(5, 11),   // Ataque entre 5–10
                    Defensa = rng.Next(5, 11)   // Defensa entre 5–10
                };
                lista.Add(cristal);
            }

            return lista;
        }
    }

}

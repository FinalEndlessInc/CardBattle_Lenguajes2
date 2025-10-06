using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardBattle
{
	public class Jugador
	{
		public string Nombre { get; private set; }

		public int ataque_total { get; set; }
		public int defensa_total { get; set; }
		public int puntos {  get; set; }
		public List<CartaCriatura> MazoPropioCriatura { get; private set; }
		public List<CristalElemental> MazoPropioCristales { get; private set; }

		private List<CartaCriatura> coleccionCriaturas;
		private List<CristalElemental> coleccionCristales;

		public Jugador(string nombre, List<CartaCriatura> coleccionCriaturas, List<CristalElemental> coleccionCristales)
		{
			Nombre = nombre;
			this.coleccionCriaturas = new List<CartaCriatura>(coleccionCriaturas);
			this.coleccionCristales = new List<CristalElemental>(coleccionCristales);

			MazoPropioCriatura = new List<CartaCriatura>();
			MazoPropioCristales = new List<CristalElemental>();

			AsignarMazosIniciales();
		}

		private void AsignarMazosIniciales()
		{
			var random = new Random();

			//Seleccionar 5 criaturas aleatorias de la coleccion
			MazoPropioCriatura = coleccionCriaturas
				.OrderBy(x => random.Next())
				.Take(5)
				.ToList();

			//Seleccionar 5 cristales aleatorios de la coleccion
			MazoPropioCristales = coleccionCristales
				.OrderBy(x => random.Next())
				.Take(5)
				.ToList();
		}

		//Metodo para mostrar informacion del jugador
		public void MostrarInformacion()
		{
			Console.WriteLine($"=== JUGADOR: {Nombre} ===");
			Console.WriteLine($"Cartas en colección: {coleccionCriaturas.Count} criaturas, {coleccionCristales.Count} cristales");
			Console.WriteLine($"Cartas en mazo: {MazoPropioCriatura.Count} criaturas, {MazoPropioCristales.Count} cristales");
		}

		//Metodo para mostrar el mazo actual del jugador
		public void MostrarMazoActual()
		{
			Console.WriteLine($"\n=== MAZO DE {Nombre.ToUpper()} ===");

			Console.WriteLine("\n--- CRIATURAS (5 cartas) ---");
			foreach (var criatura in MazoPropioCriatura)
			{
				Console.WriteLine($"- {criatura.Nombre} | Nvl: {criatura.NivelEvolucion} | " +
								$"Elemento: {criatura.Tipo} | ATK: {criatura.Ataque} | DEF: {criatura.Defensa}");
			}

			Console.WriteLine("\n--- CRISTALES ELEMENTALES (5 cartas) ---");
			foreach (var cristal in MazoPropioCristales)
			{
				Console.WriteLine($"- Cristal {cristal.Tipo} | ATK: {cristal.Ataque} | DEF: {cristal.Defensa}");
			}
			Console.WriteLine();
		}

		/*Metodo para mostrar la colección completa (En caso de algun error aqui se serciora de que todo este bien )
		public void MostrarColeccionCompleta()
		{
			Console.WriteLine($"\n=== COLECCIÓN COMPLETA DE {Nombre.ToUpper()} ===");

			Console.WriteLine("\n--- TODAS LAS CRIATURAS ---");
			var criaturasPorNivel = coleccionCriaturas.GroupBy(c => c.NivelEvolucion).OrderBy(g => g.Key);
			foreach (var grupo in criaturasPorNivel)
			{
				Console.WriteLine($"Nivel {grupo.Key}: {grupo.Count()} criaturas");
				foreach (var criatura in grupo)
				{
					Console.WriteLine($"  - {criatura.Nombre} | {criatura.Tipo} | ATK: {criatura.Ataque} | DEF: {criatura.Defensa}");
				}
			}

			Console.WriteLine("\n--- TODOS LOS CRISTALES ---");
			var cristalesPorElemento = coleccionCristales.GroupBy(c => c.Tipo).OrderBy(g => g.Key);
			foreach (var grupo in cristalesPorElemento)
			{
				Console.WriteLine($"{grupo.Key}: {grupo.Count()} cristales");
				foreach (var cristal in grupo)
				{
					Console.WriteLine($"  - ATK: {cristal.Ataque} | DEF: {cristal.Defensa}");
				}
			}
		}
		*/

		//Metodos para analisis de sinergia (Robin Usa este codigo de base para la suma en caso de que sea el caso)
		//Este comprobacion lo hace con todas las cartas, en el juego tiene que ser con las que saca 
		public void AnalizarSinergias()
		{
			Console.WriteLine($"\n=== ANÁLISIS DE SINERGIAS - {Nombre} ===");

			foreach (var criatura in MazoPropioCriatura)
			{
				var cristalesCompatibles = MazoPropioCristales
					.Where(c =>
						 {
							 // Caso 1: Mismo elemento
							 if (c.Tipo == criatura.Tipo)
								 return true;

							// Caso 2: Cristal es Especial
							 if (c.Tipo == TipoElemento.Especial)
								return true;

							// Caso 3: Criatura es Especial
							 if (criatura.Tipo == TipoElemento.Especial)
								 return true;

							// No hay compatibilidad
								 return false;
						})
					 .ToList();

				if (cristalesCompatibles.Any())
				{
					Console.WriteLine($"La criatura '{criatura.Nombre}' tiene {cristalesCompatibles.Count} " +
									$"cristales {criatura.Tipo} compatibles:");

					foreach (var cristal in cristalesCompatibles)
					{
						int atkCombinado = criatura.Ataque + cristal.Ataque;
						int defCombinada = criatura.Defensa + cristal.Defensa;
						Console.WriteLine($"  + Cristal: ATK+{cristal.Ataque} DEF+{cristal.Defensa} " +
										$"(Total: ATK {atkCombinado} DEF {defCombinada})");
					}
				}
				else
				{
					Console.WriteLine($"La criatura '{criatura.Nombre}' no tiene cristales {criatura.Tipo} compatibles");
				}
			}
		}

		
	}
}

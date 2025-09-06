// EJEMPLO INTENCIONALMENTE INCORRECTO:
// Viola SRP y Creator — este código debe refactorizarse para aplicar los principios.

/*
❓ Reto guiado:
Tenemos este código de un sistema de cine. A primera vista funciona: 
muestra películas, calcula la duración total y hasta guarda la cartelera en un archivo.

👉 La pregunta es: 
¿Qué principios de GRASP estamos violando aquí y cómo lo refactorizarías?

🎯 Condiciones del reto:
1. SRP (Single Responsibility Principle):
   - Cada clase debe tener una sola responsabilidad clara.
   - Pelicula debería SOLO representar los datos de una película, 
     no encargarse de mostrar detalles ni de guardar archivos.
   - Cartelera debería gestionar la lista de películas, 
     no depender de que otras clases creen instancias.

2. Creator (Creador):
   - La clase que contiene o usa a otra clase debe encargarse de crearla.
   - En este caso, Cartelera debería tener un método como 
     AgregarPelicula(string titulo, int duracion) que cree internamente la Pelicula.
   - Actualmente, Main crea las películas y se las pasa a Cartelera, lo cual rompe el principio.

3. Objetivo de la refactorización:
   - Separar responsabilidades (datos, lógica de negocio, persistencia, presentación).
   - Hacer que Cartelera cree las películas cuando se agregan.
   - Dejar que Main solo controle el flujo general del programa, 
     sin hacer cálculos ni lógica de negocio.
*/

using System;
using System.Collections.Generic;
using System.IO;

namespace CineDemoIncorrecto
{
    public class Pelicula
    {
        public string Titulo { get; }
        public int DuracionMinutos { get; }

        public Pelicula(string titulo, int duracionMinutos)
        {
            Titulo = titulo;
            DuracionMinutos = duracionMinutos;
        }

        // SRP violado: aquí mezclamos responsabilidad de presentación.
        public string ObtenerDetalle()
        {
            return $"{Titulo} - {DuracionMinutos} min";
        }

        // SRP violado: aquí mezclamos responsabilidad de persistencia.
        public static void GuardarCarteleraEnArchivo(string ruta, List<Pelicula> peliculas)
        {
            using (var sw = new StreamWriter(ruta))
            {
                foreach (var p in peliculas)
                {
                    sw.WriteLine(p.ObtenerDetalle());
                }
            }
        }
    }

    public class Cartelera
    {
        private readonly List<Pelicula> _peliculas = new List<Pelicula>();

        // Creator violado: se espera recibir Pelicula ya creada desde fuera.
        public void AgregarPelicula(Pelicula pelicula)
        {
            _peliculas.Add(pelicula);
        }

        public void MostrarCartelera()
        {
            Console.WriteLine("Cartelera:");
            foreach (var p in _peliculas)
            {
                Console.WriteLine(p.ObtenerDetalle());
            }
        }

        public IReadOnlyList<Pelicula> GetPeliculas() => _peliculas.AsReadOnly();
    }

    class CineDemo
    {
        static void Main()
        {
            var cartelera = new Cartelera();

            // Creator violado: Main crea las películas en lugar de Cartelera.
            var pelicula1 = new Pelicula("Matrix", 136);
            var pelicula2 = new Pelicula("Interstellar", 169);
            var pelicula3 = new Pelicula("Inception", 148);

            cartelera.AgregarPelicula(pelicula1);
            cartelera.AgregarPelicula(pelicula2);
            cartelera.AgregarPelicula(pelicula3);

            cartelera.MostrarCartelera();

            // Lógica de negocio dispersa: cálculo en Main.
            int total = 0;
            foreach (var p in cartelera.GetPeliculas())
            {
                total += p.DuracionMinutos;
            }
            Console.WriteLine($"Duración total: {total} min");

            // Persistencia llamada desde Main usando Pelicula (responsabilidad en mal lugar).
            Pelicula.GuardarCarteleraEnArchivo("cartelera.txt", new List<Pelicula>(cartelera.GetPeliculas()));
            Console.WriteLine("Cartelera guardada en 'cartelera.txt'");
        }
    }
}

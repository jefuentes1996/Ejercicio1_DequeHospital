using System;
using Ejercicio1_DequeHospital.Modelos;
using Ejercicio1_DequeHospital.Estructuras;

namespace Ejercicio1_DequeHospital.Problemas
{
    public static class Problema1
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== PROBLEMA 1 — COLA DOBLE DEL HOSPITAL ===\n");

            var deque = new Deque<Paciente>();

            Console.WriteLine("Operación: Agregar al frente → Ana");
            deque.AgregarFrente(new Paciente(1, "Ana", "alta"));
            Mostrar(deque);

            Console.WriteLine("Operación: Agregar al final → Luis");
            deque.AgregarFinal(new Paciente(2, "Luis", "baja"));
            Mostrar(deque);

            Console.WriteLine("Operación: Agregar al frente → María");
            deque.AgregarFrente(new Paciente(3, "María", "alta"));
            Mostrar(deque);

            Console.WriteLine("Operación: Agregar al final → Carlos");
            deque.AgregarFinal(new Paciente(4, "Carlos", "media"));
            Mostrar(deque);

            Console.WriteLine("Operación: Eliminar por el frente");
            deque.EliminarFrente();
            Mostrar(deque);

            Console.WriteLine("Operación: Agregar al frente → Jorge");
            deque.AgregarFrente(new Paciente(5, "Jorge", "alta"));
            Mostrar(deque);

            Console.WriteLine("Operación: Eliminar por el final");
            deque.EliminarFinal();
            Mostrar(deque);

            Console.WriteLine("\n=== RESULTADOS FINALES ===");
            var final = deque.ObtenerElementos();

            var primero = final.GetEnumerator();
            primero.MoveNext();
            Console.WriteLine($"Paciente atendido primero: {primero.Current}");

            Paciente ultimo = default!;
            foreach (var p in final) ultimo = p;
            Console.WriteLine($"Paciente al final: {ultimo}");

            Console.WriteLine("\n=== FIN DEL PROBLEMA ===");
        }

        private static void Mostrar(Deque<Paciente> deque)
        {
            Console.Write("Cola (frente → final): ");

            bool primera = true;
            foreach (var p in deque.ObtenerElementos())
            {
                if (primera)
                {
                    Console.Write($"[FRENTE] {p} ");
                    primera = false;
                }
                else
                {
                    Console.Write($"→ {p} ");
                }
            }

            Console.WriteLine("[FINAL]");
            Console.WriteLine();
        }
    }
}

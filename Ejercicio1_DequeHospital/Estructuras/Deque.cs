using System.Collections.Generic;

namespace Ejercicio1_DequeHospital.Estructuras
{
    public class Deque<T>
    {
        private LinkedList<T> lista = new LinkedList<T>();

        public void AgregarFrente(T item) => lista.AddFirst(item);

        public void AgregarFinal(T item) => lista.AddLast(item);

        public T? EliminarFrente()
        {
            if (lista.Count == 0) return default;

            var valor = lista.First!.Value;
            lista.RemoveFirst();
            return valor;
        }

        public T? EliminarFinal()
        {
            if (lista.Count == 0) return default;

            var valor = lista.Last!.Value;
            lista.RemoveLast();
            return valor;
        }

        public IEnumerable<T> ObtenerElementos() => lista;
    }
}

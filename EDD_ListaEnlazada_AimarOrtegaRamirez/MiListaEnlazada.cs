using System;
using System.Text;

namespace EDD_ListaEnlazada_AimarOrtegaRamirez
{
    public class MiListaEnlazada
    {
        //Atributos 
        private Nodo? _inicio;      //primer nodo
        private Nodo? _fin;         //ultimo nodo 
        private int _cantidad;      //cuantos nodos hay (longitud) 

        //Constructor
        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        //Propiedades
        public bool EstaVacia
        {
            get { return _inicio == null; }
        }

        public int Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        //metodos
        private Nodo ObtenerNodo(int posicion)      //devuelve el nodo de la posicion enviada
        {
            Nodo actual = _inicio!;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }
            return actual;
        }
        //1. agregar
        public void Agregar(int valor)
        {
            Nodo nuevo = new Nodo(valor);

            if (_fin == null)       //solo 1 nodo 
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else                    //ya hay nodos
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

        //2. insertar
        public bool Insertar(int posicion, int valor)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;                                   //No se puede insertar

            if (posicion == _cantidad)          //no hay nodos antes, se agrega al final
            {
                Agregar(valor);                 
                return true;
            }

            //Los demás casos: 
            Nodo nuevo = new Nodo(valor);           

            if (posicion == 0)           //recorrer 1
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else               //recorrer 2          
            {
                Nodo anterior = ObtenerNodo(posicion - 1);
                nuevo.Siguiente = anterior.Siguiente;  
                anterior.Siguiente = nuevo;            
            }
            _cantidad++;
            return true;
        }
        //3. Eliminar
        public bool Eliminar(int posicion)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;                       //No se puede eliminar

            if (posicion == 0)                    //eliminar el primer nodo
            {
                _inicio = _inicio!.Siguiente;     
                if (_inicio == null)              
                    _fin = null;
            }
            else
            {
                Nodo anterior = ObtenerNodo(posicion - 1);
                Nodo eliminado = anterior.Siguiente!;
                anterior.Siguiente = eliminado.Siguiente;  
                if (eliminado == _fin)
                    _fin = anterior;
            }
            _cantidad--;
            return true;
        }

        //4. Cambiar
        public bool Cambiar(int posicion, int valor)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;                       //no se puede cambiar

            ObtenerNodo(posicion).Dato = valor;     //cambiar el valor del nodo
            return true;
        }

        //5. Llenar
        public void Llenar(int cantidad, int minimo, int maximo, int semilla)
        {
            Vaciar();
            Random random = new Random(semilla);
            for (int i = 0; i < cantidad; i++)      //llenar los nodos con datos random
            {
                Agregar(random.Next(minimo, maximo + 1));
            }
        }

        public void Vaciar()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }
        //6. Tostring
        public override string ToString()
        {
            return ToString(_cantidad);
        }
        public string ToString(int maximo)
        {
            if (EstaVacia)
                return "Lista vacía";

            StringBuilder texto = new StringBuilder();
            Nodo? actual = _inicio;
            int mostrados = 0;

            while (actual != null && mostrados < maximo)   //mientras no llegue al final de la lista y no se hayan mostrado todos los elementos
            {
                texto.Append(actual.Dato);      //construir la cadena desde el inicio 
                if (actual.Siguiente != null)       //no ha llegado al final de la lista
                    texto.Append(" > ");    //concatenarle un separador
                actual = actual.Siguiente;  //avanzar al siguiente nodo
                mostrados++;
            }

            if (actual != null)         //ya  no se mostraron todos los elementos 
                texto.Append("... (" + (_cantidad - mostrados) + " mas)");

            return texto.ToString();
        }
        //7. Es par
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;   // si el residuo entre 2 es 0, es par
        }

        //8. Es primo
        public bool EsPrimo(int numero)
        {
            if (numero < 2)          // 0, 1 y negativos no son primos
                return false;

            int limite = (int)Math.Sqrt(numero);   // se calcula una sola vez
            for (int i = 2; i <= limite; i++)
            {
                if (numero % i == 0)
                    return false;
            }
            return true;
        }
        //9. Obtener pares
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo? actual = _inicio;
            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    pares.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return pares;
        }
        //10. Obtener primos
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo? actual = _inicio;
            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    primos.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return primos;
        }

        //11. Busqueda secuencial
        public int BusquedaSecuencial(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;
            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;
                actual = actual.Siguiente;
                posicion++;
            }
            return -1;      //no se encontro
        }
        //12. Busqueda secuencial mejorada 
        public int BusquedaSecuencialMejorada(int valor, out int comparaciones)
        {
            comparaciones = 0;
            Nodo? actual = _inicio;
            int posicion = 0;
            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato == valor)
                    return posicion;
                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        //13. Buscar todos
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo? actual = _inicio;
            int posicion = 0;
            while (actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);
                actual = actual.Siguiente;
                posicion++;
            }
            return posiciones;
        }

        //14. Burbuja
        public void OrdenamientoBurbuja()
        {
            if (_cantidad < 2) return;

            bool huboCambio;
            Nodo? limite = null;   // desde aquí hasta el final ya está ordenado

            do
            {
                huboCambio = false;
                Nodo actual = _inicio!;

                while (actual.Siguiente != limite)
                {
                    Nodo siguiente = actual.Siguiente!;
                    if (actual.Dato > siguiente.Dato)
                    {
                        int temporal = actual.Dato;
                        actual.Dato = siguiente.Dato;
                        siguiente.Dato = temporal;
                        huboCambio = true;
                    }
                    actual = siguiente;
                }
                limite = actual;
            } while (huboCambio);
        }

        //15. Seleccion
        public void OrdenamientoSeleccion()
        {
            Nodo? i = _inicio;

            while (i != null && i.Siguiente != null)
            {
                Nodo minimo = i;
                Nodo? j = i.Siguiente;

                while (j != null)
                {
                    if (j.Dato < minimo.Dato)
                        minimo = j;
                    j = j.Siguiente;
                }

                if (minimo != i)
                {
                    int temporal = i.Dato;
                    i.Dato = minimo.Dato;
                    minimo.Dato = temporal;
                }
                i = i.Siguiente;
            }
        }

        //16. Insercion
        public void OrdenamientoInsercion()
        {
            if (_cantidad < 2) return;

            Nodo? ordenada = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo? siguiente = actual.Siguiente;   

                if (ordenada == null || actual.Dato <= ordenada.Dato)
                {
                    actual.Siguiente = ordenada;      
                    ordenada = actual;
                }
                else
                {
                    Nodo buscador = ordenada;
                    while (buscador.Siguiente != null && buscador.Siguiente.Dato < actual.Dato)
                    {
                        buscador = buscador.Siguiente;
                    }
                    actual.Siguiente = buscador.Siguiente;
                    buscador.Siguiente = actual;
                }

                actual = siguiente;
            }

            _inicio = ordenada;

            Nodo ultimo = _inicio!;
            while (ultimo.Siguiente != null)
                ultimo = ultimo.Siguiente;
            _fin = ultimo;
        }

    }
}

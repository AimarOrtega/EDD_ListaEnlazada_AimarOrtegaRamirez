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
        }

        //metodos
        private Nodo ObtenerNodo(int posicion)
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

            if (_fin == null)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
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
                return false;

            if (posicion == _cantidad)  
            {
                Agregar(valor);
                return true;
            }

            Nodo nuevo = new Nodo(valor);

            if (posicion == 0)           
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else                         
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
                return false;

            if (posicion == 0)                    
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
                return false;

            ObtenerNodo(posicion).Dato = valor;  
            return true;
        }

        //5. Llenar
        public void Llenar(int cantidad, int minimo, int maximo, int semilla)
        {
            Vaciar();
            Random random = new Random(semilla);
            for (int i = 0; i < cantidad; i++)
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

            while (actual != null && mostrados < maximo)
            {
                texto.Append(actual.Dato);
                if (actual.Siguiente != null)
                    texto.Append(" > ");
                actual = actual.Siguiente;
                mostrados++;
            }

            if (actual != null)   
                texto.Append("... (" + (_cantidad - mostrados) + " más)");

            return texto.ToString();
        }

    }
}

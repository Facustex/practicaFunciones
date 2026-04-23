using System.Globalization;

namespace practicaFunciones
{
    public  class Persona
    {
        public int id;
        public string nombre;
        public string apellido;

        public Persona (int a,string b, String c)
        {
            this.id = a;
            this.nombre = b;
            this.apellido = c;

        }
    }

    public class Producto
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public double precio { get; set; }
        public Producto(int id, string nombre, double precio)
        {
            this.id = id;
            this.nombre = nombre;
            this.precio = precio;
        }
        public string Mostrar(int id, string nombre, double precio)
        {
            return $"Id: {id}, Nombre: {nombre}, Precio: {precio}, ";
        }
    }

    public class Compra 
    { 
        public int id { get; set; }
        public double total { get; set; }
        public int cantidad { get; set; }
        public Compra (int id, double total, int cantidad)
        {
            this.id = id;
            this.total = total;
            this.cantidad = cantidad;
        }
        public string Mostrar(int id, double total, int cantidad)
        {
            return $"Id: {id}, Total: {total}, Cantidad: {cantidad}, ";
        }
    }












        internal class Program
    {

        public static bool EsPrimo(int numero)
        {
            if (numero <= 1) return false; // Los números menores o iguales a 1 no son primos
            for (int i = 2; i < numero; i++) // Itera desde 2 hasta el número - 1
            {
                if (numero % i == 0) return false; // Si el número es divisible por 'i', no es primo
            }
            return true; // Si no se encontró divisor, el número es primo
        }

        public static void Sumar_dos_numeros(int n1, int n2)
        {
            int r = n1 + n2;
            Console.WriteLine(r);
        }
        static void Main(string[] args)
        {
            /*
            int[] notas = { 6, 5, 8 };

            int t = 0;
            for (int i = 0; i < notas.Length; i++)
            {
                t = notas[i] + t;
            }
            int promedio = 0;
            promedio = t / notas.Length;

            Console.WriteLine($"su nota final es : {promedio}");
            */
            Persona persona1 = new Persona(1, "Juan", "Morales");

            Persona persona2 = new Persona(2, "Rosalia", "Perez");


            List<Persona> mis_personas = new() { persona1, persona2 };

            for (int i = 0; i < mis_personas.Count; i++)
            {
                Console.WriteLine(mis_personas[i].nombre);
            }

            // inicio punto 2
            int[] numeros = { 1, 2, 3, 4, 5, 6 };
            int suma = 0;
            double promedio = 0;

            for (int i = 0; i < numeros.Length; i++)
            {
                suma = suma + numeros[i];
            }
            promedio = (double)suma / numeros.Length;

            Console.WriteLine($"La suma es: {suma}");
            Console.WriteLine($"El promedio es: {promedio}");
            // fin punto 2


            // inicio punto 4
            List<Producto> productos = new()
            {
                new Producto (1,"Manzana", 300),
                new Producto (2,"Banana", 200),
                new Producto (3,"Naranja", 250)
            };

            List<Compra> compras = new()
            {
                new Compra (1, 600, 2),
                new Compra (2, 400, 2),
                new Compra (3, 500, 2)
            };
            // fin punto 4

            // inicio punto 5
            foreach (var elemento in productos)
            {
                Console.WriteLine(elemento.Mostrar(elemento.id, elemento.nombre, elemento.precio));
            }

            foreach (var compra in compras)
            {
                Console.WriteLine(compra.Mostrar(compra.id, compra.total, compra.cantidad));
            }
            // fin punto 5
                


























        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_MarcosViza_04.IA
{
    abstract class FiguraGeometrica
    {
        public abstract string Descripcion();
        public abstract double Area();
    }

    class Cuadrilatero : FiguraGeometrica
    {
        private double baseCuadrilatero;
        private double altura;

        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }

        public override string Descripcion()
        {
            return "Figura geométrica Cuadrilátero";
        }

        public override double Area()
        {
            return this.baseCuadrilatero * this.altura;
        }
    }

    class Triangulo : FiguraGeometrica
    {
        private double baseTriangulo;
        private double altura;

        public Triangulo(double baseTriangulo, double altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
        }

        public override string Descripcion()
        {
            return "Figura geométrica Triángulo";
        }

        public override double Area()
        {
            return (this.baseTriangulo * this.altura) / 2;
        }
    }

    class Circulo : FiguraGeometrica
    {
        private double radio;

        public Circulo(double radio)
        {
            this.radio = radio;
        }

        public override string Descripcion()
        {
            return "Figura geométrica Círculo";
        }

        public override double Area()
        {
            return (this.radio * this.radio) * Math.PI;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione una Figura Geométrica");
            Console.WriteLine("1. Cuadrilátero");
            Console.WriteLine("2. Triángulo");
            Console.WriteLine("3. Círculo");

            int opcion = 0;
            bool opcionValida = false;
            while (!opcionValida)
            {
                Console.Write("Ingrese un número entero del 1 al 3: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out opcion) && opcion >= 1 && opcion <= 3)
                {
                    opcionValida = true;
                }
                else
                {
                    Console.WriteLine("Error: Opción no válida. Por favor, intente de nuevo.");
                }
            }

            FiguraGeometrica figura = null;

            Func<string, double> leerDimension = (mensaje) =>
            {
                double dimension;
                while (true)
                {
                    Console.Write(mensaje);
                    if (double.TryParse(Console.ReadLine(), out dimension))
                    {
                        return dimension;
                    }
                    Console.WriteLine("Error: Entrada inválida. Por favor, ingrese un número.");
                }
            };

            switch (opcion)
            {
                case 1:
                    double baseC = leerDimension("Ingrese la base del Cuadrilátero: ");
                    double alturaC = leerDimension("Ingrese la altura del Cuadrilátero: ");
                    figura = new Cuadrilatero(baseC, alturaC);
                    break;
                case 2:
                    double baseT = leerDimension("Ingrese la base del Triángulo: ");
                    double alturaT = leerDimension("Ingrese la altura del Triángulo: ");
                    figura = new Triangulo(baseT, alturaT);
                    break;
                case 3:
                    double radio = leerDimension("Ingrese el radio del Círculo: ");
                    figura = new Circulo(radio);
                    break;
            }

            if (figura != null)
            {
                Console.WriteLine(figura.Descripcion());
                Console.WriteLine($"El área es: {figura.Area():F2}");
            }

            Console.ReadKey();
        }
    }
}
using System;

namespace Geometria
{
    // ============================
    // CLASE CIRCULO
    // ============================
    public class Circulo
    {
        // Encapsulamos el radio (double)
        private double _radio;

        // Propiedad pública con validación
        public double Radio
        {
            get { return _radio; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("El radio debe ser mayor que cero.");
                }
                _radio = value;
            }
        }

        // Constructor
        public Circulo(double radio)
        {
            Radio = radio;
        }

        // Método para calcular el área
        // Fórmula: PI * radio^2
        public double CalcularArea()
        {
            return Math.PI * _radio * _radio;
        }

        // Método para calcular el perímetro
        // Fórmula: 2 * PI * radio
        public double CalcularPerimetro()
        {
            return 2 * Math.PI * _radio;
        }
    }

    // ============================
    // CLASE RECTANGULO
    // ============================
    public class Rectangulo
    {
        // Encapsulamos ancho y alto
        private double _ancho;
        private double _alto;

        // Propiedades con validación
        public double Ancho
        {
            get { return _ancho; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El ancho debe ser mayor que cero.");
                _ancho = value;
            }
        }

        public double Alto
        {
            get { return _alto; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El alto debe ser mayor que cero.");
                _alto = value;
            }
        }

        // Constructor
        public Rectangulo(double ancho, double alto)
        {
            Ancho = ancho;
            Alto = alto;
        }

        // Método para calcular el área
        // Fórmula: ancho * alto
        public double CalcularArea()
        {
            return _ancho * _alto;
        }

        // Método para calcular el perímetro
        // Fórmula: 2*(ancho + alto)
        public double CalcularPerimetro()
        {
            return 2 * (_ancho + _alto);
        }
    }

    // ============================
    // PROGRAMA PRINCIPAL
    // ============================
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Crear un círculo con radio 5
                Circulo c = new Circulo(5);

                Console.WriteLine("=== CÍRCULO ===");
                Console.WriteLine("Radio: " + c.Radio);
                Console.WriteLine("Área: " + c.CalcularArea());
                Console.WriteLine("Perímetro: " + c.CalcularPerimetro());
                Console.WriteLine();

                // Crear un rectángulo con ancho 4 y alto 7
                Rectangulo r = new Rectangulo(4, 7);

                Console.WriteLine("=== RECTÁNGULO ===");
                Console.WriteLine("Ancho: " + r.Ancho);
                Console.WriteLine("Alto: " + r.Alto);
                Console.WriteLine("Área: " + r.CalcularArea());
                Console.WriteLine("Perímetro: " + r.CalcularPerimetro());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

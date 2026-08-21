Punto punto1 = new Punto(0, 0);
Punto punto2 = new Punto(10, 0);
Punto punto3 = new Punto(10, 5);
Punto punto4 = new Punto(0, 5);

Rectangulo rectangulo = new Rectangulo(punto1, punto2, punto3, punto4);

Console.WriteLine("Área: " + rectangulo.CalcularArea());
Console.WriteLine("Perímetro: " + rectangulo.CalcularPerimetro());


public class Punto
{
    public double X { get; set; }
    public double Y { get; set; }

    public Punto(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double Distancia(Punto otro)
    {
        return Math.Sqrt(
            Math.Pow(otro.X - X, 2) +
            Math.Pow(otro.Y - Y, 2)
        );
    }
}

public class Rectangulo
{
    public Punto Punto1 { get; set; }
    public Punto Punto2 { get; set; }
    public Punto Punto3 { get; set; }
    public Punto Punto4 { get; set; }

    public Rectangulo(Punto punto1, Punto punto2, Punto punto3, Punto punto4)
    {
        Punto1 = punto1;
        Punto2 = punto2;
        Punto3 = punto3;
        Punto4 = punto4;
    }

    public double CalcularArea()
    {
        double largo = Punto1.Distancia(Punto2);
        double ancho = Punto1.Distancia(Punto4);

        return largo * ancho;
    }

    public double CalcularPerimetro()
    {
        double largo = Punto1.Distancia(Punto2);
        double ancho = Punto1.Distancia(Punto4);

        return 2 * (largo + ancho);
    }
}
//Desarrolle un programa que calcule la distancia total recorrida en kilómetros 
//por un ciclista en el malecón de San Juan del Sur, utilizando como entradas 
//la velocidad promedio en kilómetros por hora y el tiempo recorrido, ambos proporcionados por el usuario.

Console.Write("Ingrese la velocidad promedio en km/h: ");
double velocidad = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese el tiempo recorrido en horas: ");
double tiempo = Convert.ToDouble(Console.ReadLine());

if (velocidad < 0 || tiempo < 0)
{
    Console.WriteLine("Error: La velocidad y el tiempo no pueden ser valores negativos.");
}
else
{
    double distancia = velocidad * tiempo;
    Console.WriteLine($"\nLa distancia total recorrida es de {distancia:F2} kilómetros.");
}
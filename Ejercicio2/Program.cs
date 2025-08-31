//Desarrolle un programa que calcule el tiempo total en horas de un viaje en bus desde Managua a Granada, 
//donde el usuario ingresa la velocidad promedio en kilómetros por hora como entrada, asumiendo una distancia fija de 40 kilómetros.

const int distancia = 40;
Console.Write(" Ingrese la velocidad promedio en KM/H: ");
double velocidad = Convert.ToDouble(Console.ReadLine());
if (velocidad <= 0)
{
    Console.WriteLine("Error: La velocidad debe ser mayor a cero.");
}
else
{
    double tiempoEnHoras = distancia / velocidad;
    Console.WriteLine($"\nEl tiempo estimado del viaje es de {tiempoEnHoras:F2} horas.");
}
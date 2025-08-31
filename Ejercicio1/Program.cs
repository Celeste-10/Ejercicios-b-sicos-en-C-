//Desarrolle un programa que calcule el área total en manzanas de un terreno rectangular en una finca nicaragüense, 
//donde el usuario ingresa la longitud y el ancho en varas (1 manzana = 1,428.8 varas²), 
//utilizando una cantidad fija de 5 varas de ancho y la longitud como entrada.

const int ancho = 5;
const double varas_por_manzana = 1428.8;

Console.Write(" Ingresa la longitud del terreno en varas: ");
string entrada = Console.ReadLine();
double longitud = Convert.ToDouble(entrada);

double area_varas = longitud * ancho;
double area_manzanas = area_varas / varas_por_manzana;

Console.WriteLine($"El terreno tiene {area_manzanas:F4} manzanas.");

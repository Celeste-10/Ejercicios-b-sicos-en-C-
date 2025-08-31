//Desarrolle un programa que calcule la cantidad total de baldes de leche producida en un día 
//en una lechería de Estelí, utilizando como entradas el volumen promedio por vaca en litros y el 
//número total de vacas ordeñadas, ambos proporcionados por el usuario (1 balde = 20 litros).

Console.Write("Ingrese el volumen promedio de leche por vaca en litros: ");
double volumenLitrosPorVaca = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese el número total de vacas ordeñadas: ");
int numeroTotalVacas = Convert.ToInt32(Console.ReadLine());

const int litrosPorBalde = 20;

double volumenTotalLitros = volumenLitrosPorVaca * numeroTotalVacas;

double totalBaldes = volumenTotalLitros / litrosPorBalde;

Console.WriteLine($"\nProducción total del día:");
Console.WriteLine($"Volumen total de leche: {volumenTotalLitros:F2} litros");
Console.WriteLine($"Cantidad total de baldes de leche: {totalBaldes:F2} baldes");
    
int ax, ay, bx, by, cx, cy, sx, sy;
Console.WriteLine("Bienvenidos al programa para calcular una imagen escalada");

int[,] matriz = new int[2, 2];
int contador = 1;

for (int i = 0; i < matriz.GetLength(1); i++)
{
    for (int j = 0; j < matriz.GetLength(0); j++)
    {
        matriz[i, j] = contador++;
        Console.WriteLine("ingrese los valores de ax y ay [i,j]");
        matriz[i, j] = Convert.ToInt32(Console.ReadLine());

    }

    int columnas = matriz.GetLength(1);
    int contadorImpresion = 0;
    Console.WriteLine("Matriz ingresada: ");

    Console.WriteLine("\nValores de los vectores ax y ay son:");
    foreach (int num in matriz)
    {
        Console.WriteLine(num);
    }
}

int[,] matrizEscalada= new int[2, 2];
Console.WriteLine("ingrese el valor de escalamiento para sx");
sx=int.Parse(Console.ReadLine());
Console.WriteLine("Ingrese el valor de escalamiento para sy");
sy=int.Parse(Console.ReadLine());

for (int i = 0;i < 2; i++)
{
    for (int j = 0;j < 2; j++)
    {
        if (j == 0)
        {
            matrizEscalada[i,j]=matriz[i,j] * sx;
        }
        else
        {
            matrizEscalada[i, j] = matriz[i,j]*sy;
        }
    }
}
Console.WriteLine("Matriz escalada:");

for (int i = 0; i < 2; i++)
{
    for (int j = 0; j < 2; j++)
    {
        Console.Write(matrizEscalada[i, j] + " ");
    }
    Console.WriteLine();
}

using System;

class MaiorNumero
{
    public int[] numeros;
    public int maior;
    public int posicao;

    public MaiorNumero()
    {
        numeros = new int[100];
        maior = int.MinValue;
    }

    public void LerNumeros()
    {
        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine($"Digite um número {i+1} ");
            numeros[i] = int.Parse(Console.ReadLine());

            if (numeros[i] > maior)
            {
                maior = numeros[i];
                posicao = i + 1; // posição começa em 1
            }
        }
    }

    public void MostrarResultado()
    {
        Console.WriteLine("o maior número é " + maior);
        Console.WriteLine("esta na posição" + posicao);
    }
}
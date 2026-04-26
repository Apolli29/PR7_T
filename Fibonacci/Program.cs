using System;

namespace Fibonacci;

/// <summary>
/// Содержит пример отладки программы для вычисления числа Фибоначчи.
/// </summary>

internal static class Program
{
    /// <summary>
    /// Запускает программу и выводит результат вычисления.
    /// </summary>
    private static void Main()
    {
        int result = Fibonacci(5);

        Console.WriteLine(result);
    }

    /// <summary>
    /// Вычисляет число Фибоначчи по указанному индексу.
    /// </summary>
    /// <param name="n">Позиция числа в последовательности Фибоначчи.</param>
    /// <returns>Значение числа Фибоначчи для указанной позиции.</returns>
    private static int Fibonacci(int n)
    {
        int n1 = 0;
        int n2 = 1;
        int sum;

        for (int i = 2; i <= n; i++)
        {
            sum = n1 + n2;
            n1 = n2;
            n2 = sum;
        }

        return n == 0 ? n1 : n2;
    }
}

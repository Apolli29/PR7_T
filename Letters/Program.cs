using System;

/// <summary>
/// Содержит пример для отладки массива, цикла и вызова метода.
/// </summary>
class ArrayExample
{
    /// <summary>
    /// Запускает программу.
    /// </summary>
    static void Main()
    {
        char[] letters = { 'f', 'r', 'e', 'd', ' ', 's', 'm', 'i', 't', 'h' };
        string name = "";
        int[] a = new int[10];
        for (int i = 0; i < letters.Length; i++)
        {
            name += letters[i];
            a[i] = i + 1;
            SendMessage(name, a[i]);
        }

        Console.ReadKey();
    }

    /// <summary>
    /// Выводит сообщение в консоль.
    /// </summary>
    /// <param name="name">Строка, сформированная из массива символов.</param>
    /// <param name="msg">Текущий номер итерации.</param>
    static void SendMessage(string name, int msg)
    {
        Console.WriteLine("Hello, " + name + "! Count to " + msg);
    }
}

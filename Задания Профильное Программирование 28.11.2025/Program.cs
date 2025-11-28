using System;
using System.IO;

namespace Задания_Профильное_Программирование_28._11._2025
{
    internal class Program
    {
        // Будем сохранять и получать данные в той же папке (файлов немного, так удобнее)
        private static readonly string InputTxtPath = "input.txt";
        private static readonly string OutputTxtPath = "output.txt";
        /// <summary>
        /// Решает условие задачи, т.е. возвращает минимальное кол-во минут, за которое один из братьев сможет перетащить всю капусту.
        /// </summary>
        /// <param name="n">Кол-во кочанов капусты</param>
        /// <param name="k">Кол-во кочанов капусты за один заход</param>
        /// <param name="t">Затраты времени за один заход</param>
        /// <returns>Минимальное кол-во минут, нужное для решение задачи</returns>
        private static int Solve(int n, int k, int t) // Код будет повторяться два раза
        {
            int sol = (int)Math.Ceiling((decimal)n / k); // Минимальное кол-во заходов

            return sol * t;
        }
        /// <summary>
        /// Задание #1; "Собираем урожай"
        /// </summary>
        static void Main()
        {
            if (!File.Exists(InputTxtPath)) // Мы можем начать работу без output.txt, но не без input.txt
                File.WriteAllText(InputTxtPath, "15 4 3 5 10");

            string[] args = File.ReadAllText(InputTxtPath).Split(' ');
            int[] input = new int[5]; // Значения по порядку: n, k1, t1, k2, t2 (Значения переменных описаны в тексте задачи)

            for (int i = 0; i < input.Length; i++) // Если в файле будет больше 5 значений, то код выдаст ошибку.
                input[i] = int.Parse(args[i].ToString());

            int res1 = Solve(input[0], input[1], input[2]); // Кол-во минут для Пети
            int res2 = Solve(input[0], input[3], input[4]); // Кол-во минут для брата Пети

            File.WriteAllText(OutputTxtPath, Math.Min(res1, res2).ToString()); // Выводим значения во второй файл
        }
    }
}

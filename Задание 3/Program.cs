using System.Collections.Generic;
using System.IO;

namespace Задание_3
{
    internal class Program
    {
        // Будем сохранять и получать данные в той же папке (файлов немного, так удобнее)
        private static readonly string InputTxtPath = "input.txt";
        private static readonly string OutputTxtPath = "output.txt";
        /// <summary>
        /// Задание #3; "Новогодний бал"
        /// </summary>
        static void Main()
        {
            if (!File.Exists(InputTxtPath)) // Мы можем начать работу без output.txt, но не без input.txt
                File.WriteAllText(InputTxtPath, "3\n1500 1000 1600\n2\n1700 1000"); // \n - единственный способ изобразить Enter в коде

            string[] args = File.ReadAllText(InputTxtPath).Split('\n'); // Сначала делим на строки
            int n = int.Parse(args[0]);
            int m = int.Parse(args[2]);
            // Потом на пробелы
            int[] ns = new int[n];
            int[] ms = new int[m];
            for(int i = 0; i < n; i++)
            {
                string[] split = args[1].Split(' ');
                ns[i] = int.Parse(split[i]);
            }
            for (int i = 0; i < m; i++)
            {
                string[] split = args[3].Split(' ');
                ms[i] = int.Parse(split[i]);
            }

            // Чтобы вывести кол-во пар, мы должны знать какие девочки уже заняты.
            // Для чего, я создам List, который будет хранить уже занятые значения в массиве ms
            List<int> tms = new List<int>();
            int answer = 0;

            foreach(int maleHeight in ns)
                for(int i = 0; i < m; i++)
                    if(maleHeight >= ms[i] && !tms.Contains(i)) // После чего, проверяем каждую девочку для мальчика, и, если она не занята, увеличивает кол-во пар.
                    {
                        tms.Add(i);
                        answer++;
                    }

            File.WriteAllText(OutputTxtPath, answer.ToString());
        }
    }
}
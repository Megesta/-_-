using System.IO;

namespace Задание_2
{
    internal class Program
    {
        // Будем сохранять и получать данные в той же папке (файлов немного, так удобнее)
        private static readonly string InputTxtPath = "input.txt";
        private static readonly string OutputTxtPath = "output.txt";

        // Просто признаю, что не могу точно сказать, работают ли знаки больше/меньше на char
        private static readonly string Order = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        /// <summary>
        /// Возвращает наибольший символ в массиве letters;
        /// Большим считается тот символ, индекс которого в строке 'Order' ближе всего к максимальному значению
        /// </summary>
        /// <param name="letters">Массив, в котором будет проводиться проверка</param>
        /// <returns>Больший символ</returns>
        private static char GetBiggestLetter(string letters)
        {
            int best = -1;
            foreach(char c in letters)
            {
                int index = Order.IndexOf(c);
                if (best < index)
                    best = index;
            }
            return Order[best]; // Выведет ошибку, если не было найдено ни одного совпадения
        }
        /// <summary>
        /// Задание #2; "Максимум из строк"
        /// </summary>
        static void Main()
        {
            if (!File.Exists(InputTxtPath)) // Мы можем начать работу без output.txt, но не без input.txt
                File.WriteAllText(InputTxtPath, "ABC\nACC\nABD"); // \n - единственный способ изобразить Enter в коде

            string[] args = File.ReadAllText(InputTxtPath).Split('\n');
            int stringLength = args[0].Length; // Длина вводного значения в каждой строке, т.к. в задаче указано, что строки равны по длине.

            char[,] matrix = new char[args.Length, stringLength]; // Проще всего будет превратить вводные данные в двумерную матрицу и просматривать столбцы.
            for(int i = 0; i < args.Length; i++)
                for (int j = 0; j < stringLength; j++)
                    matrix[i, j] = args[i][j];

            string answer = ""; // Сюда я буду добавлять самые большие значения, после чего в конце строка примет вид ответа.
            
            for (int i = 0; i < stringLength; i++)
            {
                string line = "";
                for (int j = 0; j < args.Length; j++)
                    line += matrix[j, i];

                answer += GetBiggestLetter(line);
            }

            File.WriteAllText(OutputTxtPath, answer);
        }
    }
}

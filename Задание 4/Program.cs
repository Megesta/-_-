using System.Collections.Generic;
using System.IO;

namespace Задание_4
{
    internal class Program
    {
        // Будем сохранять и получать данные в той же папке (файлов немного, так удобнее)
        private static readonly string InputTxtPath = "input.txt";
        private static readonly string OutputTxtPath = "output.txt";
        // В коде используется повторяющийся набор значений, который можно преобразовать в класс для более лёгкой работы
        /// <summary>
        /// Простейший класс для хранения двух типов данных, вместо массива на два значения
        /// </summary>
        class Level
        {
            /// <summary>
            /// Кол-во патронов, необходимое для прохождения уровня
            /// </summary>
            public int Ammo { get; set; }
            /// <summary>
            /// Кол-во патронов, которое можно получить в секретной комнате уровня
            /// </summary>
            public int Bonus { get; set; }
            /// <summary>
            /// Инициализирует класс в соответствии с параметрами
            /// </summary>
            /// <param name="ammo">Кол-во патронов, необходимое для прохождения уровня</param>
            /// <param name="bonus">Кол-во патронов, которое можно получить в секретной комнате уровня</param>
            public Level(int ammo, int bonus)
            {
                Ammo = ammo;
                Bonus = bonus;
            }
        }
        /// <summary>
        /// Задание #4; "Прохождение игрушки"
        /// </summary>
        static void Main()
        {
            if (!File.Exists(InputTxtPath)) // Мы можем начать работу без output.txt, но не без input.txt
                File.WriteAllText(InputTxtPath, "10 3\n10 20\n10 10\n10 10"); // \n - единственный способ изобразить Enter в коде

            string[] args = File.ReadAllText(InputTxtPath).Split('\n');
            string[] split1 = args[0].Split(' ');
            int s = int.Parse(split1[0]);
            int n = int.Parse(split1[1]);

            Level[] levels = new Level[n];
            for (int i = 0; i < n; i++)
            {
                string[] split2 = args[i + 1].Split(' '); // i + 1 нужно потому, что первое значение в массиве args занимают другие числа
                levels[i] = new Level(int.Parse(split2[0]), int.Parse(split2[1]));
            }

            List<int> answer = new List<int>(); // Здесь мы будем хранить номера левелов, где необходимо посещение секретной комнаты
            for (int i = 0; i < n; i++) // Для продвижения по уровням, нам необходимо знать требующееся кол-во патронов на следующем уровне
            {
                Level current = levels[i];

                if (i + 1 < n) // Мы не можем допустить, чтобы код проверял значение не существующей ячейки
                {
                    Level next = levels[i + 1];
                    s -= current.Ammo;

                    if (s < 0) // Персонажу не хватило патронов, чтобы пройти уровень
                    {
                        File.WriteAllText(OutputTxtPath, "-1");
                        return;
                    }

                    if (s <= 0 || next.Ammo > s)
                    {
                        s += current.Bonus;
                        answer.Add(i);
                    }
                }
                else // В случае, если текущий уровень - последний
                {
                    s -= current.Ammo;
                    // Нет смысла добавлять бонус к текущему кол-ву патронов, т.к. использовать их можно только на следующем уровне (по условию задачи)
                    if (s < 0)
                    {
                        File.WriteAllText(OutputTxtPath, "-1");
                        return;
                    }
                }
            }
            
            string answerString = ""; // Превращаем массив в строку
            foreach (int index in answer)
                answerString += answerString == "" ? (index + 1).ToString() : $" {index + 1}";

            File.WriteAllText(OutputTxtPath, $"{answer.Count}\n{answerString}"); // Выводим в соответствии с заданием
        }
    }
}

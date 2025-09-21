namespace shcherbakov_Danil_ISP_232_LAB_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
              int[] numbers;

              int[] nums = new int[4];

               int[] nums2 = new int[4] { 1, 2, 3, 5};

               int[] nums3 = new int[] { 1, 2, 3, 5 };

                int[] nums4 = new[] { 1, 2, 3, 5 };

                int[] nums5 ={ 1, 2, 3, 5 };

                 int[] nums6 = [ 1, 2, 3, 5 ];

            */
            /*
            int[] numbers = [1, 2, 3, 5];
            Console.WriteLine(numbers[3]); //5
            var n = numbers[1]; //2
            Console.WriteLine(n); //2

            numbers[1] = 505;
            Console.WriteLine(numbers[1]); //505
            */
            /*
            int[] numbers = [1, 2, 3, 5];
            Console.WriteLine(numbers[6]); //Ошибка
            */
            /*
            int[] numbers = [1, 2, 3, 5];
            Console.WriteLine(numbers.Length); // 4

            Console.WriteLine(numbers[numbers.Length - 1]); // 5
            Console.WriteLine(numbers[numbers.Length - 2]); // 3
            Console.WriteLine(numbers[numbers.Length - 3]); // 2

            Console.WriteLine(numbers[^1]);// 5
            Console.WriteLine(numbers[^2]);// 3
            Console.WriteLine(numbers[^3]);// 2
            */
            /*
            int[] numbers = [1, 2, 3, 5];
            foreach(int i in  numbers)
            {
                Console.WriteLine(i);
            }
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = numbers[i] * 2;
                Console.WriteLine(numbers[i]);
            }
            */
            /*
            int[] numbers = [1, 2, 3, 5];
            int i = 0;
            while (i < numbers.Length)
            {
                Console.WriteLine(numbers[i]);
                i++;
            }
            */
            /*
            int[] nums1 = [0, 1, 2, 3, 4, 5];
            int[,] nums2 = { { 0, 1, 2}, { 3, 4, 5 } };
            */
            /*
            object[] student = ["Ivan", "Igor", 4, 4.6, 'c'];
            student[4] = 4;
            dynamic[] student2 = ["Ivan", "Igor", 4, 4.6, 'c'];
            student2[4] = 4;
            Console.WriteLine(student[4].GetType());
            Console.WriteLine(student2[4].GetType());
            */
            /*
            int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
            45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            int result = 0;
            foreach (var number in numbers)
            {
                if(number > 0)
                    result++;
            }
            Console.WriteLine($"Число эл > 0: {result}");
            */
            /*
            int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
            45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            int result = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > 0)
                    result++;
            }
            Console.WriteLine($"Число эл > 0: {result}");
            */
            /*
            int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
            45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            int result = 0;
            int i = 0;
            while (i < numbers.Length)
            {
                if (numbers[i] > 0)
                    result++;
                i++;
            }
            Console.WriteLine($"Число эл > 0: {result}");
            */
            /*
            int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
            45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            int n = numbers.Length;
            int k = n / 2;
            int temp;
            for (int i = 0; i < k; i++)
            {
                temp = numbers[i];
                numbers[i] = numbers[n - i - 1];
                numbers[n - i - 1] = temp;
            }
            foreach (int i in numbers)
            {
                Console.WriteLine($"{i} \t");
            }
            */
            /*
            int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
            int temp; 
            for (int i = 0;i < nums.Length - 1;i++)
            {
                for (int j = i+1;j < nums.Length;j++)
                {
                    if(nums[j] < nums[i])
                    {
                        temp = nums[i];
                        nums[i] = nums[j];
                        nums[j] = temp;
                    }
                }
            }
            Console.WriteLine("Вывод отсортированного массива");
            for(int i = 0; i < nums.Length;i++)
            {
                Console.WriteLine(nums[i]);
            }
            */

            /*
            //List<string> people = new List<string>();
            List<string> people = [];
            //List<string> student = new List<string>() { "Иван", "Игорь", "Александр" };
            List<string> student = [ "Иван", "Игорь", "Александр" ];
            var yourStudent = new List<string>(student);

            //List<string> stugs = new List<string>(10);
            List<string> stugs = new(10);
            */
            /*
            List<string> student = ["Билли", "Игорь", "Степан"];
            string firstStudent = student[0];
            Console.WriteLine(firstStudent);
            student[0] = "Богдан";
            Console.WriteLine(student[0]);
            Console.WriteLine(student.Count);
            foreach(var person in student)
            {
                Console.WriteLine(person);
            }
            */
            /*
            List<string> student = ["Билли", "Игорь", "Степан"];
            student.Add("Van");
            student.AddRange(["Anton", "Denis"]);
            student.Insert(1, "Kirill");
            student.InsertRange(2, ["Mike", "Kate"]);
            student.Insert(7, "Mihail");
            foreach(var person in student)
            {
                Console.WriteLine(person);
            }
            */
            /*
            var people = new List<string>() { "Eugene", "Mike",
            "Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };
            people.RemoveAt(1);
            people.Remove("Tom");
            people.RemoveRange(1, 2);
            people.Clear();
            */
            //Задание 1
            /*
            string[] items = { "sword", 
                "shield", "potion", "sword", "potion", "potion" };
            */
            // Задание 2
            /*
            int[] ochki = [10, 20, 15, 30, 25];
            Console.WriteLine(ochki.Sum());
            */
            //Задание 3
            /*
            int[] ochki = [1, 3, 7, 2, 5];
            int max = -100;
            for (int i = 0; i < ochki.Length;i++)
            {
                if(ochki[i] > max)
                {
                    max = ochki[i];
                }
            }
            Console.WriteLine(max);
            */
            //Задание 4
            /*
            int[] ochki = [1, 2, 3, 4, 5];
            int chet = 0;
            int nechet = 0;
            for (int i = 0; i < ochki.Length; i++)
            {
                if (ochki[i] % 2 == 0)
                {
                    chet++;
                }
                else
                {
                    nechet++;
                }
            }
            Console.WriteLine(chet);
            Console.WriteLine(nechet);
            */
            // Задание 5
            /*
            int[] ochki = [120, 95, 110, 105, 100];
            int min = ochki.Max();
            for (int i = 0; i < ochki.Length; i++)
            {
                if (ochki[i] < min)
                {
                    min = ochki[i];
                }
            }
            Console.WriteLine(min);
            */
            //Задание 6
            /*
            string[] ochki = ["win", "loss", "win", "win", "loss"];
            int count_win = 0;
            int count_loss = 0;
            for (int i = 0; i < ochki.Length; i++)
            {
                if (ochki[i] == "win")
                {
                    count_win++;
                }
                else
                {
                    count_loss++;
                }
            }
            Console.WriteLine(count_win);
            Console.WriteLine(count_loss);
            */
            //Задание 7
            /*
            int[] ochki = [15, 20, 25, 30, 10];
            int suma = 0;
            int dlina = ochki.Length;
            for(int i = 0;  i < dlina; i++)
            {
                suma += ochki[i];
            }
            Console.WriteLine(suma/dlina);
            */
            //Задание 8
            /*
            string[] ochki = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
            for(int i = 0; i < ochki.Length; i++)
            {
                if (ochki[i] == "Ласточка")
                {
                    ochki[i] = "Кошка";
                }
            }
            for(int i = 0;i < ochki.Length; i++)
            {
                Console.WriteLine(ochki[i]);
            }
            */
            //Задание 9
            /*
            string[] ochki = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            string[] ochki2 = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
            for (int i = 0; i < ochki.Length; i++)
            {
                Console.WriteLine($"{ochki2[i]}: {ochki[i]}");
            }
            */
        }
    }
}

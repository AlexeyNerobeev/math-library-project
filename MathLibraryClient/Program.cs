using MathLibrary;

namespace MathLibraryClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы MathLibrary.dll ===\n");
            double x = 10, y = 4;

            // Используем статические методы из класса Calculator
            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine("----------------------------------------------------");

            // Добавьте обработчик ошибки деления на ноль
            try
            {
                // Попробуем деление на ноль и выводим результат
                Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");
                Calculator.Divide(x, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\n--- Проверка чисел на простоту ---");
            // создаем массив целых чисел
            int[] numbersToCheck = { 1, 2, 3, 4, 17, 25, 97 };
            // проходимся по массиву проверяем числа
            foreach (int num in numbersToCheck)
            {
                try
                {
                    bool isPrime = Calculator.IsPrime(num);
                    Console.WriteLine($"Число {num} является простым? -> {isPrime}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка при проверке числа {num}: {ex.Message}");
                }
            }

            // Демонстрация новых методов
            Console.WriteLine("\n--- Новый функционал ---");

            // Тестирование Power
            try
            {
                Console.WriteLine($"Возведение в степень: {2} ^ {3} = {Calculator.Power(2, 3)}");
                Console.WriteLine($"Возведение в степень: {4} ^ {0.5} = {Calculator.Power(4, 0.5)}");

                // Тестирование с недопустимыми параметрами
                Console.WriteLine($"Возведение в степень: {-4} ^ {0.5} = {Calculator.Power(-4, 0.5)}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при возведении в степень: {ex.Message}");
            }

            Console.WriteLine("----------------------------------------------------");

            // Тестирование Factorial
            try
            {
                Console.WriteLine($"Факториал {5} = {Calculator.Factorial(5)}");
                Console.WriteLine($"Факториал {0} = {Calculator.Factorial(0)}");

                // Попытка вычислить факториал отрицательного числа
                Calculator.Factorial(-1);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при вычислении факториала: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Переполнение при вычислении факториала: {ex.Message}");
            }

            // Тестирование SolveQuadratic
            Console.WriteLine("\n--- Решение квадратных уравнений ---");

            // Уравнение с двумя корнями: x^2 - 5x + 6 = 0
            double? root1, root2;
            try
            {
                bool hasRealRoots = Calculator.SolveQuadratic(1, -5, 6, out root1, out root2);
                Console.WriteLine($"Уравнение: x^2 - 5x + 6 = 0");
                Console.WriteLine($"Имеет действительные корни: {hasRealRoots}");
                if (hasRealRoots)
                {
                    Console.WriteLine($"Корни: x1 = {root1}, x2 = {root2}");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при решении уравнения: {ex.Message}");
            }

            // Уравнение с одним корнем: x^2 - 4x + 4 = 0
            try
            {
                bool hasRealRoots = Calculator.SolveQuadratic(1, -4, 4, out root1, out root2);
                Console.WriteLine($"\nУравнение: x^2 - 4x + 4 = 0");
                Console.WriteLine($"Имеет действительные корни: {hasRealRoots}");
                if (hasRealRoots)
                {
                    Console.WriteLine($"Корни: x1 = {root1}, x2 = {root2}");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при решении уравнения: {ex.Message}");
            }

            // Уравнение без действительных корней: x^2 + 1 = 0
            try
            {
                bool hasRealRoots = Calculator.SolveQuadratic(1, 0, 1, out root1, out root2);
                Console.WriteLine($"\nУравнение: x^2 + 1 = 0");
                Console.WriteLine($"Имеет действительные корни: {hasRealRoots}");
                if (hasRealRoots)
                {
                    Console.WriteLine($"Корни: x1 = {root1}, x2 = {root2}");
                }
                else
                {
                    Console.WriteLine("Действительных корней нет");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при решении уравнения: {ex.Message}");
            }

            // Тестирование граничных случаев
            Console.WriteLine("\n--- Граничные случаи ---");

            // Нулевой коэффициент a
            try
            {
                bool hasRealRoots = Calculator.SolveQuadratic(0, 2, 3, out root1, out root2);
                Console.WriteLine($"Уравнение: 0*x^2 + 2x + 3 = 0");
                Console.WriteLine($"Имеет действительные корни: {hasRealRoots}");
                if (hasRealRoots)
                {
                    Console.WriteLine($"Корень: x = {root1}");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при решении уравнения: {ex.Message}");
            }

            // Очень большие числа для факториала
            try
            {
                Console.WriteLine($"Факториал {20} = {Calculator.Factorial(20)}");
                Calculator.Factorial(50); // Это вызовет переполнение
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Переполнение при вычислении факториала: {ex.Message}"); //переполнение
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при вычислении факториала: {ex.Message}"); //ошибка
            }
        }
    }
}
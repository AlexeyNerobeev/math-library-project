// Подключаем пространство имен из нашей DLL
using MathLibrary;

namespace MathLibraryClient
{
    /// <summary>
    /// Клиентское приложение для демонстрации работы математической библиотеки
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Точка входа в приложение
        /// </summary>
        public static void Main(string[] args)
        {
            try
            {
                DemoBasicOperations();
                Console.WriteLine("----------------------------");
                DemoPrimeNumbers();
                Console.WriteLine("----------------------------");
                DemoAdvancedFunctions();
                Console.WriteLine("----------------------------");
                DemoQuadraticEquations();
                Console.WriteLine("----------------------------");
                DemoEdgeCases();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Демонстрация базовых арифметических операций
        /// </summary>
        private static void DemoBasicOperations()
        {
            Console.WriteLine("=== Демонстрация работы MathLibrary.dll ===\n");

            const double x = 10, y = 4;

            Console.WriteLine("--- Базовые арифметические операции ---");

            // Безопасное выполнение операций с обработкой исключений
            SafeExecute(() => Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}"));
            SafeExecute(() => Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}"));
            SafeExecute(() => Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}"));
            SafeExecute(() => Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}"));

            // Демонстрация обработки ошибки деления на ноль
            SafeExecute(() =>
            {
                Console.WriteLine($"Деление на ноль: {x} / 0 = {Calculator.Divide(x, 0)}");
            }, "Деление на ноль");
        }

        /// <summary>
        /// Демонстрация проверки чисел на простоту
        /// </summary>
        private static void DemoPrimeNumbers()
        {
            Console.WriteLine("\n--- Проверка чисел на простоту ---");

            int[] numbersToCheck = { 1, 2, 3, 4, 17, 25, 97, 100 };

            foreach (int num in numbersToCheck)
            {
                SafeExecute(() =>
                {
                    bool isPrime = Calculator.IsPrime(num);
                    Console.WriteLine($"Число {num,3} является простым? -> {isPrime,5}");
                }, $"проверка числа {num} на простоту");
            }
        }

        /// <summary>
        /// Демонстрация расширенных математических функций
        /// </summary>
        private static void DemoAdvancedFunctions()
        {
            Console.WriteLine("\n--- Расширенные математические функции ---");

            // Тестирование возведения в степень
            var powerTests = new[] { (2.0, 3.0), (4.0, 0.5), (5.0, 2.0), (-2.0, 3.0) };

            foreach (var (number, power) in powerTests)
            {
                SafeExecute(() =>
                {
                    double result = Calculator.Power(number, power);
                    Console.WriteLine($"Возведение в степень: {number} ^ {power} = {result}");
                }, $"возведение {number} в степень {power}");
            }

            // Тестирование факториала
            int[] factorialTests = { 0, 5, 7, 10, 20 };

            foreach (int n in factorialTests)
            {
                SafeExecute(() =>
                {
                    long result = Calculator.Factorial(n);
                    Console.WriteLine($"Факториал {n,2} = {result,20}");
                }, $"вычисление факториала {n}");
            }
        }

        /// <summary>
        /// Демонстрация решения квадратных уравнений
        /// </summary>
        private static void DemoQuadraticEquations()
        {
            Console.WriteLine("\n--- Решение квадратных уравнений ---");

            // Тестовые случаи для квадратных уравнений
            var equations = new[]
            {
                (1.0, -5.0, 6.0, "x² - 5x + 6 = 0"),           // Два корня
                (1.0, -4.0, 4.0, "x² - 4x + 4 = 0"),           // Один корень
                (1.0, 0.0, 1.0, "x² + 1 = 0"),                 // Нет действительных корней
                (2.0, -3.0, -2.0, "2x² - 3x - 2 = 0"),         // Два корня
                (1.0, 2.0, 5.0, "x² + 2x + 5 = 0")            // Нет действительных корней
            };

            foreach (var (a, b, c, description) in equations)
            {
                SafeExecute(() =>
                {
                    double? root1, root2;
                    bool hasRealRoots = Calculator.SolveQuadratic(a, b, c, out root1, out root2);

                    Console.WriteLine($"Уравнение: {description}");
                    Console.WriteLine($"  Имеет действительные корни: {hasRealRoots}");

                    if (hasRealRoots)
                    {
                        Console.WriteLine($"  Корни: x1 = {root1:F4}, x2 = {root2:F4}");
                    }
                    else
                    {
                        Console.WriteLine("  Действительных корней нет");
                    }
                }, $"решение уравнения {description}");
            }
        }

        /// <summary>
        /// Демонстрация граничных случаев и обработки ошибок
        /// </summary>
        private static void DemoEdgeCases()
        {
            Console.WriteLine("\n--- Граничные случаи и обработка ошибок ---");

            // Тестирование специальных значений
            SafeExecute(() => Calculator.Add(double.NaN, 5), "сложение с NaN");
            SafeExecute(() => Calculator.Divide(1, 0), "деление на ноль");
            SafeExecute(() => Calculator.Factorial(-5), "факториал отрицательного числа");
            SafeExecute(() => Calculator.Factorial(25), "факториал с переполнением");
            SafeExecute(() => Calculator.Power(-4, 0.5), "возведение отрицательного числа в дробную степень");

            // Тестирование вырожденных уравнений
            var degenerateEquations = new[]
            {
                (0.0, 0.0, 0.0, "0 = 0"),
                (0.0, 0.0, 1.0, "1 = 0"),
                (0.0, 2.0, 3.0, "2x + 3 = 0")
            };

            foreach (var (a, b, c, description) in degenerateEquations)
            {
                SafeExecute(() =>
                {
                    double? root1, root2;
                    Calculator.SolveQuadratic(a, b, c, out root1, out root2);
                }, $"решение вырожденного уравнения {description}");
            }
        }

        /// <summary>
        /// Безопасное выполнение операции с перехватом исключений
        /// </summary>
        /// <param name="action">Выполняемая операция</param>
        /// <param name="operationName">Название операции для сообщения об ошибке</param>
        private static void SafeExecute(Action action, string operationName = "операция")
        {
            try
            {
                action();
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка при {operationName}: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при {operationName}: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Переполнение при {operationName}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при {operationName}: {ex.Message}");
            }
        }
    }
}
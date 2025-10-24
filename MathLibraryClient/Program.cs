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
                DemoPrimeNumbers();
                DemoAdvancedFunctions();
                DemoQuadraticEquations();
                DemoNewGeometryFunctions();
                DemoTemperatureConversions();
                DemoEdgeCases();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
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
        /// Демонстрация новых геометрических функций
        /// </summary>
        private static void DemoNewGeometryFunctions()
        {
            Console.WriteLine("\n--- Новые геометрические функции ---");

            // Демонстрация вычисления площади круга
            double[] radii = { 0, 1, 2.5, 10, 100 };

            Console.WriteLine("--- Вычисление площади круга и длины окружности ---");
            foreach (double radius in radii)
            {
                SafeExecute(() =>
                {
                    double area = Calculator.CalculateCircleArea(radius);
                    double circumference = Calculator.CalculateCircumference(radius);
                    Console.WriteLine($"Радиус: {radius,5} -> Площадь = {area,8:F2}, Длина окружности = {circumference,8:F2}");
                }, $"вычисление для радиуса {radius}");
            }

            // Демонстрация вычисления гипотенузы
            var triangles = new[]
            {
                (3.0, 4.0),
                (5.0, 12.0),
                (1.0, 1.0),
                (8.0, 15.0),
                (7.0, 24.0)
            };

            Console.WriteLine("\n--- Вычисление гипотенузы (теорема Пифагора) ---");
            foreach (var (a, b) in triangles)
            {
                SafeExecute(() =>
                {
                    double hypotenuse = Calculator.CalculateHypotenuse(a, b);
                    double area = Calculator.CalculateRightTriangleArea(a, b);
                    bool isRight = Calculator.IsRightTriangle(a, b, hypotenuse);

                    Console.WriteLine($"Катеты: {a,3} и {b,3} -> " +
                                    $"Гипотенуза = {hypotenuse,6:F2}, " +
                                    $"Площадь = {area,6:F2}, " +
                                    $"Прямоугольный: {isRight}");
                }, $"вычисление гипотенузы для катетов {a}, {b}");
            }

            // Проверка треугольников на прямоугольность
            Console.WriteLine("\n--- Проверка треугольников на прямоугольность ---");
            var triangleTests = new[]
            {
                (3.0, 4.0, 5.0, true),
                (5.0, 12.0, 13.0, true),
                (6.0, 8.0, 10.0, true),
                (2.0, 3.0, 4.0, false),
                (1.0, 1.0, Math.Sqrt(2), true)
            };

            foreach (var (a, b, c, expected) in triangleTests)
            {
                SafeExecute(() =>
                {
                    bool isRight = Calculator.IsRightTriangle(a, b, c);
                    string status = isRight == expected ? "✓" : "✗";
                    Console.WriteLine($"Треугольник ({a}, {b}, {c}): " +
                                    $"Прямоугольный = {isRight,5} {status} (ожидалось: {expected})");
                }, $"проверка треугольника ({a}, {b}, {c})");
            }
        }

        /// <summary>
        /// Демонстрация конвертации температур
        /// </summary>
        private static void DemoTemperatureConversions()
        {
            Console.WriteLine("\n--- Конвертация температур ---");

            // Конвертация Цельсий -> Фаренгейт
            double[] celsiusTemperatures = { -40, -20, 0, 20, 37, 100, 500 };

            Console.WriteLine("Цельсий -> Фаренгейт:");
            foreach (double celsius in celsiusTemperatures)
            {
                SafeExecute(() =>
                {
                    double fahrenheit = Calculator.CelsiusToFahrenheit(celsius);
                    Console.WriteLine($"{celsius,6}°C = {fahrenheit,6:F1}°F");
                }, $"конвертация {celsius}°C в Фаренгейт");
            }

            // Конвертация Фаренгейт -> Цельсий
            double[] fahrenheitTemperatures = { -40, 0, 32, 68, 98.6, 212, 1000 };

            Console.WriteLine("\nФаренгейт -> Цельсий:");
            foreach (double fahrenheit in fahrenheitTemperatures)
            {
                SafeExecute(() =>
                {
                    double celsius = Calculator.FahrenheitToCelsius(fahrenheit);
                    Console.WriteLine($"{fahrenheit,6}°F = {celsius,6:F1}°C");
                }, $"конвертация {fahrenheit}°F в Цельсий");
            }

            // Конвертация Цельсий -> Кельвин
            Console.WriteLine("\nЦельсий -> Кельвин:");
            double[] kelvinTests = { -273.15, -100, 0, 25, 100, 1000 };

            foreach (double celsius in kelvinTests)
            {
                SafeExecute(() =>
                {
                    double kelvin = Calculator.CelsiusToKelvin(celsius);
                    Console.WriteLine($"{celsius,7}°C = {kelvin,7:F2}K");
                }, $"конвертация {celsius}°C в Кельвин");
            }

            // Конвертация Кельвин -> Цельсий
            Console.WriteLine("\nКельвин -> Цельсий:");
            double[] kelvinToCelsiusTests = { 0, 100, 273.15, 300, 373.15, 1000 };

            foreach (double kelvin in kelvinToCelsiusTests)
            {
                SafeExecute(() =>
                {
                    double celsius = Calculator.KelvinToCelsius(kelvin);
                    Console.WriteLine($"{kelvin,7}K = {celsius,7:F2}°C");
                }, $"конвертация {kelvin}K в Цельсий");
            }

            // Демонстрация температурной шкалы
            Console.WriteLine("\n--- Температурная шкала ---");
            double[] keyTemperatures = { -273.15, -40, 0, 37, 100 };

            foreach (double celsius in keyTemperatures)
            {
                SafeExecute(() =>
                {
                    double fahrenheit = Calculator.CelsiusToFahrenheit(celsius);
                    double kelvin = Calculator.CelsiusToKelvin(celsius);

                    Console.WriteLine($"{celsius,7}°C = {fahrenheit,7:F1}°F = {kelvin,7:F2}K");
                }, $"конвертация температур для {celsius}°C");
            }
        }

        /// <summary>
        /// Демонстрация граничных случаев и обработки ошибок
        /// </summary>
        private static void DemoEdgeCases()
        {
            Console.WriteLine("\n--- Граничные случаи и обработка ошибок ---");

            // Тестирование специальных значений
            Console.WriteLine("\n--- Тестирование ошибочных сценариев ---");

            SafeExecute(() => Calculator.Add(double.NaN, 5), "сложение с NaN");
            SafeExecute(() => Calculator.Divide(1, 0), "деление на ноль");
            SafeExecute(() => Calculator.Factorial(-5), "факториал отрицательного числа");
            SafeExecute(() => Calculator.Factorial(25), "факториал с переполнением");
            SafeExecute(() => Calculator.Power(-4, 0.5), "возведение отрицательного числа в дробную степень");

            // Тестирование геометрических ошибок
            SafeExecute(() => Calculator.CalculateCircleArea(-5), "площадь круга с отрицательным радиусом");
            SafeExecute(() => Calculator.CalculateHypotenuse(-3, 4), "гипотенуза с отрицательным катетом");
            SafeExecute(() => Calculator.CelsiusToFahrenheit(-300), "температура ниже абсолютного нуля");

            // Тестирование вырожденных уравнений
            var degenerateEquations = new[]
            {
                (0.0, 0.0, 0.0, "0 = 0"),
                (0.0, 0.0, 1.0, "1 = 0"),
                (0.0, 2.0, 3.0, "2x + 3 = 0")
            };

            Console.WriteLine("\n--- Вырожденные уравнения ---");
            foreach (var (a, b, c, description) in degenerateEquations)
            {
                SafeExecute(() =>
                {
                    double? root1, root2;
                    Calculator.SolveQuadratic(a, b, c, out root1, out root2);
                }, $"решение вырожденного уравнения {description}");
            }

            // Тестирование граничных случаев для температур
            Console.WriteLine("\n--- Граничные случаи температур ---");
            SafeExecute(() =>
            {
                double kelvin = Calculator.CelsiusToKelvin(-273.15);
                Console.WriteLine($"Абсолютный ноль: -273.15°C = {kelvin}K");
            }, "абсолютный ноль");

            SafeExecute(() =>
            {
                double celsius = Calculator.KelvinToCelsius(0);
                Console.WriteLine($"Ноль Кельвин: 0K = {celsius}°C");
            }, "ноль Кельвин");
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
                Console.WriteLine($"❌ Ошибка при {operationName}: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Ошибка при {operationName}: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"❌ Переполнение при {operationName}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Неожиданная ошибка при {operationName}: {ex.Message}");
            }
        }
    }
}
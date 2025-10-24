using System;
using System.Collections.Generic;

namespace MathLibrary
{
    /// <summary>
    /// Основной класс математической библиотеки.
    /// Содержит оптимизированные методы для математических операций и преобразований.
    /// </summary>
    public class Calculator
    {
        #region Константы и статические поля

        /// <summary>
        /// Максимальное значение для вычисления факториала без переполнения long
        /// </summary>
        private const int MaxFactorial = 20;

        /// <summary>
        /// Значение числа π для вычислений
        /// </summary>
        public const double PI = Math.PI;

        /// <summary>
        /// Абсолютный ноль в Цельсиях
        /// </summary>
        private const double AbsoluteZeroCelsius = -273.15;

        /// <summary>
        /// Кэш для простых чисел для ускорения проверки
        /// </summary>
        private static readonly HashSet<int> KnownPrimes = new HashSet<int> { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29 };

        /// <summary>
        /// Предвычисленные факториалы для небольших чисел
        /// </summary>
        private static readonly long[] PrecomputedFactorials =
        {
            1,      // 0!
            1,      // 1!
            2,      // 2!
            6,      // 3!
            24,     // 4!
            120,    // 5!
            720,    // 6!
            5040,   // 7!
            40320,  // 8!
            362880, // 9!
            3628800 // 10!
        };

        #endregion

        #region Новые математические функции

        /// <summary>
        /// Вычисляет площадь круга по заданному радиусу
        /// </summary>
        /// <param name="radius">Радиус круга (должен быть неотрицательным)</param>
        /// <returns>Площадь круга</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном радиусе</exception>
        public static double CalculateCircleArea(double radius)
        {
            ValidateNumbers(radius);

            if (radius < 0)
            {
                throw new ArgumentException(
                    "Радиус круга не может быть отрицательным.",
                    nameof(radius));
            }

            if (double.IsInfinity(radius))
            {
                throw new ArgumentException(
                    "Радиус не может быть бесконечностью.",
                    nameof(radius));
            }

            // Вычисляем площадь по формуле: π * r²
            double area = PI * radius * radius;

            // Проверка на переполнение
            if (double.IsInfinity(area))
            {
                throw new OverflowException(
                    "Результат вычисления площади слишком велик.");
            }

            return area;
        }

        /// <summary>
        /// Вычисляет длину окружности по заданному радиусу
        /// </summary>
        /// <param name="radius">Радиус окружности (должен быть неотрицательным)</param>
        /// <returns>Длина окружности</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном радиусе</exception>
        public static double CalculateCircumference(double radius)
        {
            ValidateNumbers(radius);

            if (radius < 0)
            {
                throw new ArgumentException(
                    "Радиус окружности не может быть отрицательным.",
                    nameof(radius));
            }

            // Вычисляем длину окружности по формуле: 2 * π * r
            return 2 * PI * radius;
        }

        /// <summary>
        /// Конвертирует температуру из Цельсия в Фаренгейт
        /// </summary>
        /// <param name="celsius">Температура в Цельсиях</param>
        /// <returns>Температура в Фаренгейтах</returns>
        /// <exception cref="ArgumentException">Выбрасывается при температуре ниже абсолютного нуля</exception>
        public static double CelsiusToFahrenheit(double celsius)
        {
            ValidateNumbers(celsius);

            // Проверка на абсолютный ноль
            if (celsius < AbsoluteZeroCelsius)
            {
                throw new ArgumentException(
                    $"Температура не может быть ниже абсолютного нуля ({AbsoluteZeroCelsius}°C).",
                    nameof(celsius));
            }

            // Формула преобразования: F = C × 9/5 + 32
            return celsius * 9.0 / 5.0 + 32.0;
        }

        /// <summary>
        /// Конвертирует температуру из Фаренгейта в Цельсий
        /// </summary>
        /// <param name="fahrenheit">Температура в Фаренгейтах</param>
        /// <returns>Температура в Цельсиях</returns>
        /// <exception cref="ArgumentException">Выбрасывается при температуре ниже абсолютного нуля</exception>
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            ValidateNumbers(fahrenheit);

            // Вычисляем соответствующую температуру в Цельсиях для проверки абсолютного нуля
            double celsius = (fahrenheit - 32.0) * 5.0 / 9.0;

            if (celsius < AbsoluteZeroCelsius)
            {
                throw new ArgumentException(
                    $"Температура не может быть ниже абсолютного нуля ({celsius:F2}°C соответствует {fahrenheit}°F).",
                    nameof(fahrenheit));
            }

            return celsius;
        }

        /// <summary>
        /// Конвертирует температуру из Цельсия в Кельвины
        /// </summary>
        /// <param name="celsius">Температура в Цельсиях</param>
        /// <returns>Температура в Кельвинах</returns>
        /// <exception cref="ArgumentException">Выбрасывается при температуре ниже абсолютного нуля</exception>
        public static double CelsiusToKelvin(double celsius)
        {
            ValidateNumbers(celsius);

            if (celsius < AbsoluteZeroCelsius)
            {
                throw new ArgumentException(
                    $"Температура не может быть ниже абсолютного нуля ({AbsoluteZeroCelsius}°C).",
                    nameof(celsius));
            }

            // Формула преобразования: K = C + 273.15
            return celsius + 273.15;
        }

        /// <summary>
        /// Конвертирует температуру из Кельвинов в Цельсий
        /// </summary>
        /// <param name="kelvin">Температура в Кельвинах</param>
        /// <returns>Температура в Цельсиях</returns>
        /// <exception cref="ArgumentException">Выбрасывается при температуре ниже абсолютного нуля</exception>
        public static double KelvinToCelsius(double kelvin)
        {
            ValidateNumbers(kelvin);

            if (kelvin < 0)
            {
                throw new ArgumentException(
                    "Температура в Кельвинах не может быть отрицательной.",
                    nameof(kelvin));
            }

            // Формула преобразования: C = K - 273.15
            return kelvin - 273.15;
        }

        /// <summary>
        /// Вычисляет длину гипотенузы прямоугольного треугольника по катетам (теорема Пифагора)
        /// </summary>
        /// <param name="a">Длина первого катета (должна быть неотрицательной)</param>
        /// <param name="b">Длина второго катета (должна быть неотрицательной)</param>
        /// <returns>Длина гипотенузы</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательных длинах катетов</exception>
        public static double CalculateHypotenuse(double a, double b)
        {
            ValidateNumbers(a, b);

            if (a < 0 || b < 0)
            {
                throw new ArgumentException(
                    "Длины катетов не могут быть отрицательными.",
                    a < 0 ? nameof(a) : nameof(b));
            }

            // Если один из катетов равен 0, гипотенуза равна другому катету
            if (a == 0) return b;
            if (b == 0) return a;

            // Вычисляем гипотенузу по теореме Пифагора: c = √(a² + b²)
            // Используем оптимизированную формулу для избежания переполнения
            double hypotenuse = OptimizedPythagorean(a, b);

            if (double.IsInfinity(hypotenuse))
            {
                throw new OverflowException(
                    "Результат вычисления гипотенузы слишком велик.");
            }

            return hypotenuse;
        }

        /// <summary>
        /// Вычисляет площадь прямоугольного треугольника по катетам
        /// </summary>
        /// <param name="a">Длина первого катета</param>
        /// <param name="b">Длина второго катета</param>
        /// <returns>Площадь треугольника</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательных длинах катетов</exception>
        public static double CalculateRightTriangleArea(double a, double b)
        {
            ValidateNumbers(a, b);

            if (a < 0 || b < 0)
            {
                throw new ArgumentException(
                    "Длины катетов не могут быть отрицательными.",
                    a < 0 ? nameof(a) : nameof(b));
            }

            // Площадь прямоугольного треугольника: S = (a * b) / 2
            double area = (a * b) / 2.0;

            if (double.IsInfinity(area))
            {
                throw new OverflowException(
                    "Результат вычисления площади слишком велик.");
            }

            return area;
        }

        /// <summary>
        /// Проверяет, является ли треугольник прямоугольным по трем сторонам
        /// </summary>
        /// <param name="a">Длина первой стороны</param>
        /// <param name="b">Длина второй стороны</param>
        /// <param name="c">Длина третьей стороны</param>
        /// <returns>true, если треугольник прямоугольный</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых длинах сторон</exception>
        public static bool IsRightTriangle(double a, double b, double c)
        {
            ValidateNumbers(a, b, c);

            if (a <= 0 || b <= 0 || c <= 0)
            {
                throw new ArgumentException(
                    "Длины сторон треугольника должны быть положительными.");
            }

            // Сортируем стороны для удобства проверки
            double[] sides = { a, b, c };
            Array.Sort(sides);

            // Проверяем теорему Пифагора для отсортированных сторон
            // sides[2] - наибольшая сторона (гипотенуза)
            double tolerance = 1e-10; // Допуск для сравнения чисел с плавающей точкой
            double hypotenuseSquared = sides[2] * sides[2];
            double sumOfSquares = sides[0] * sides[0] + sides[1] * sides[1];

            return Math.Abs(hypotenuseSquared - sumOfSquares) < tolerance;
        }

        #endregion

        #region Существующие математические функции (без изменений)

        /// <summary>
        /// Складывает два числа с проверкой входных параметров
        /// </summary>
        public static double Add(double a, double b)
        {
            ValidateNumbers(a, b);
            return a + b;
        }

        /// <summary>
        /// Вычитает второе число из первого с проверкой входных параметров
        /// </summary>
        public static double Subtract(double a, double b)
        {
            ValidateNumbers(a, b);
            return a - b;
        }

        /// <summary>
        /// Умножает два числа с проверкой входных параметров
        /// </summary>
        public static double Multiply(double a, double b)
        {
            ValidateNumbers(a, b);
            return a * b;
        }

        /// <summary>
        /// Делит первое число на второе с проверкой входных параметров и деления на ноль
        /// </summary>
        public static double Divide(double a, double b)
        {
            ValidateNumbers(a, b);

            if (Math.Abs(b) < double.Epsilon)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }

            return a / b;
        }

        /// <summary>
        /// Проверяет, является ли число простым, используя оптимизированный алгоритм
        /// </summary>
        public static bool IsPrime(int number)
        {
            if (number < 2)
                throw new ArgumentException("Число должно быть целым числом больше или равным 2.", nameof(number));

            if (KnownPrimes.Contains(number))
                return true;

            if (number % 2 == 0)
                return number == 2;

            foreach (int prime in KnownPrimes)
            {
                if (number != prime && number % prime == 0)
                    return false;
            }

            int limit = (int)Math.Sqrt(number);
            for (int i = 3; i <= limit; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            if (number < 1000)
            {
                KnownPrimes.Add(number);
            }

            return true;
        }

        /// <summary>
        /// Возводит число в указанную степень с проверкой корректности аргументов
        /// </summary>
        public static double Power(double number, double power)
        {
            ValidateNumbers(number, power);

            if (number < 0 && Math.Abs(power % 1) > double.Epsilon)
            {
                throw new ArgumentException(
                    "Отрицательное число нельзя возводить в дробную степень.",
                    nameof(number));
            }

            double result = Math.Pow(number, power);

            if (double.IsNaN(result))
            {
                throw new ArgumentException(
                    "Результат операции не является числом. Проверьте корректность аргументов.");
            }

            return result;
        }

        /// <summary>
        /// Вычисляет факториал числа с использованием предвычисленных значений и проверкой переполнения
        /// </summary>
        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException(
                    "Факториал определен только для неотрицательных целых чисел.",
                    nameof(n));
            }

            if (n > MaxFactorial)
            {
                throw new OverflowException(
                    $"Факториал для числа {n} слишком велик и вызовет переполнение типа long. " +
                    $"Максимальное поддерживаемое значение: {MaxFactorial}.");
            }

            if (n < PrecomputedFactorials.Length)
            {
                return PrecomputedFactorials[n];
            }

            long result = PrecomputedFactorials[PrecomputedFactorials.Length - 1];

            checked
            {
                for (int i = PrecomputedFactorials.Length; i <= n; i++)
                {
                    result *= i;
                }
            }

            return result;
        }

        /// <summary>
        /// Решает квадратное уравнение ax² + bx + c = 0 с оптимизированными вычислениями
        /// </summary>
        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            ValidateNumbers(a, b, c);

            if (Math.Abs(a) < double.Epsilon)
            {
                return SolveLinearEquation(b, c, out x1, out x2);
            }

            double discriminant = ComputeDiscriminant(a, b, c);

            if (discriminant < -double.Epsilon)
            {
                return false;
            }

            ComputeRoots(a, b, discriminant, out x1, out x2);
            return true;
        }

        #endregion

        #region Приватные вспомогательные методы

        /// <summary>
        /// Оптимизированная реализация теоремы Пифагора для избежания переполнения
        /// </summary>
        private static double OptimizedPythagorean(double a, double b)
        {
            // Нормализуем значения для избежания переполнения
            double max = Math.Max(Math.Abs(a), Math.Abs(b));
            double min = Math.Min(Math.Abs(a), Math.Abs(b));

            if (max == 0) return 0;

            double ratio = min / max;
            return max * Math.Sqrt(1 + ratio * ratio);
        }

        /// <summary>
        /// Проверяет числа на корректность (не NaN и не Infinity)
        /// </summary>
        private static void ValidateNumbers(params double[] numbers)
        {
            foreach (double number in numbers)
            {
                if (double.IsNaN(number))
                {
                    throw new ArgumentException("Аргумент не может быть NaN.");
                }

                if (double.IsInfinity(number))
                {
                    throw new ArgumentException("Аргумент не может быть бесконечностью.");
                }
            }
        }

        /// <summary>
        /// Решает линейное уравнение bx + c = 0
        /// </summary>
        private static bool SolveLinearEquation(double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (Math.Abs(b) < double.Epsilon)
            {
                if (Math.Abs(c) < double.Epsilon)
                {
                    throw new ArgumentException(
                        "Уравнение 0 = 0 имеет бесконечное множество решений.");
                }
                else
                {
                    throw new ArgumentException(
                        $"Уравнение {c} = 0 не имеет решений.");
                }
            }

            x1 = -c / b;
            return true;
        }

        /// <summary>
        /// Вычисляет дискриминант с оптимизацией для больших чисел
        /// </summary>
        private static double ComputeDiscriminant(double a, double b, double c)
        {
            double b2 = b * b;
            double ac4 = 4 * a * c;

            if (double.IsInfinity(b2) || double.IsInfinity(ac4))
            {
                throw new ArgumentException(
                    "Коэффициенты уравнения слишком велики и вызывают переполнение.");
            }

            return b2 - ac4;
        }

        /// <summary>
        /// Вычисляет корни квадратного уравнения с оптимизацией точности
        /// </summary>
        private static void ComputeRoots(double a, double b, double discriminant, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (Math.Abs(discriminant) < double.Epsilon)
            {
                x1 = -b / (2 * a);
                x2 = x1;
            }
            else
            {
                double sqrtDiscriminant = Math.Sqrt(discriminant);

                if (b >= 0)
                {
                    x1 = (-b - sqrtDiscriminant) / (2 * a);
                    x2 = b / (a * x1.Value);
                }
                else
                {
                    x1 = (-b + sqrtDiscriminant) / (2 * a);
                    x2 = b / (a * x1.Value);
                }

                if (x1 > x2)
                {
                    var temp = x1;
                    x1 = x2;
                    x2 = temp;
                }
            }
        }

        #endregion
    }
}
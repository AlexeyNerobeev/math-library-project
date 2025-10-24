using System;
using System.Collections.Generic;

namespace MathLibrary
{
    /// <summary>
    /// Основной класс математической библиотеки.
    /// Содержит оптимизированные методы для математических операций.
    /// </summary>
    public class Calculator
    {
        #region Константы и статические поля

        /// <summary>
        /// Максимальное значение для вычисления факториала без переполнения long
        /// </summary>
        private const int MaxFactorial = 20;

        /// <summary>
        /// Кэш для простых чисел для ускорения проверки
        /// </summary>
        private static readonly HashSet<int> KnownPrimes = new HashSet<int> { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29 };

        /// <summary>
        /// Предвычисленные факториалы для небольших чисел
        /// </summary>
        private static readonly long[] PrecomputedFactorials =
        {
            1,  // 0!
            1,  // 1!
            2,  // 2!
            6,  // 3!
            24, // 4!
            120, // 5!
            720, // 6!
            5040, // 7!
            40320, // 8!
            362880, // 9!
            3628800 // 10!
        };

        #endregion

        #region Базовые арифметические операции

        /// <summary>
        /// Складывает два числа с проверкой входных параметров
        /// </summary>
        /// <param name="a">Первое число</param>
        /// <param name="b">Второе число</param>
        /// <returns>Сумма двух чисел</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых аргументах</exception>
        public static double Add(double a, double b)
        {
            ValidateNumbers(a, b);
            return a + b;
        }

        /// <summary>
        /// Вычитает второе число из первого с проверкой входных параметров
        /// </summary>
        /// <param name="a">Уменьшаемое</param>
        /// <param name="b">Вычитаемое</param>
        /// <returns>Разность чисел</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых аргументах</exception>
        public static double Subtract(double a, double b)
        {
            ValidateNumbers(a, b);
            return a - b;
        }

        /// <summary>
        /// Умножает два числа с проверкой входных параметров
        /// </summary>
        /// <param name="a">Первый множитель</param>
        /// <param name="b">Второй множитель</param>
        /// <returns>Произведение чисел</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых аргументах</exception>
        public static double Multiply(double a, double b)
        {
            ValidateNumbers(a, b);
            return a * b;
        }

        /// <summary>
        /// Делит первое число на второе с проверкой входных параметров и деления на ноль
        /// </summary>
        /// <param name="a">Делимое</param>
        /// <param name="b">Делитель</param>
        /// <returns>Частное чисел</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых аргументах</exception>
        /// <exception cref="DivideByZeroException">Выбрасывается при делении на ноль</exception>
        public static double Divide(double a, double b)
        {
            ValidateNumbers(a, b);

            if (Math.Abs(b) < double.Epsilon)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }

            return a / b;
        }

        #endregion

        #region Расширенные математические функции

        /// <summary>
        /// Проверяет, является ли число простым, используя оптимизированный алгоритм
        /// </summary>
        /// <param name="number">Проверяемое число</param>
        /// <returns>true, если число простое, иначе false</returns>
        /// <exception cref="ArgumentException">Выбрасывается для чисел меньше 2</exception>
        public static bool IsPrime(int number)
        {
            if (number < 2)
                throw new ArgumentException("Число должно быть целым числом больше или равным 2.", nameof(number));

            // Быстрая проверка известных простых чисел
            if (KnownPrimes.Contains(number))
                return true;

            // Быстрая проверка четных чисел
            if (number % 2 == 0)
                return number == 2;

            // Проверка делимости на известные простые числа
            foreach (int prime in KnownPrimes)
            {
                if (number != prime && number % prime == 0)
                    return false;
            }

            // Оптимизированная проверка нечетных делителей до квадратного корня
            int limit = (int)Math.Sqrt(number);
            for (int i = 3; i <= limit; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            // Добавляем в кэш для будущих проверок
            if (number < 1000)
            {
                KnownPrimes.Add(number);
            }

            return true;
        }

        /// <summary>
        /// Возводит число в указанную степень с проверкой корректности аргументов
        /// </summary>
        /// <param name="number">Основание</param>
        /// <param name="power">Показатель степени</param>
        /// <returns>Результат возведения в степень</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых аргументах</exception>
        public static double Power(double number, double power)
        {
            ValidateNumbers(number, power);

            // Специальная обработка для целых степеней отрицательных чисел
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
        /// <param name="n">Неотрицательное целое число</param>
        /// <returns>Факториал числа</returns>
        /// <exception cref="ArgumentException">Выбрасывается для отрицательных чисел</exception>
        /// <exception cref="OverflowException">Выбрасывается при переполнении</exception>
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

            // Используем предвычисленные значения для небольших n
            if (n < PrecomputedFactorials.Length)
            {
                return PrecomputedFactorials[n];
            }

            // Вычисляем для больших значений с проверкой переполнения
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
        /// <param name="a">Коэффициент при x²</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <param name="x1">Первый корень уравнения</param>
        /// <param name="x2">Второй корень уравнения</param>
        /// <returns>true, если уравнение имеет действительные корни</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых коэффициентах</exception>
        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            ValidateNumbers(a, b, c);

            // Обработка линейного уравнения (a = 0)
            if (Math.Abs(a) < double.Epsilon)
            {
                return SolveLinearEquation(b, c, out x1, out x2);
            }

            // Вычисление дискриминанта с оптимизацией для больших чисел
            double discriminant = ComputeDiscriminant(a, b, c);

            // Анализ дискриминанта
            if (discriminant < -double.Epsilon)
            {
                return false; // Действительных корней нет
            }

            // Вычисление корней с оптимизацией точности
            ComputeRoots(a, b, discriminant, out x1, out x2);
            return true;
        }

        #endregion

        #region Приватные вспомогательные методы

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
            // Используем формулу, устойчивую к потере точности
            double b2 = b * b;
            double ac4 = 4 * a * c;

            // Проверка на переполнение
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
                // Один корень кратности 2
                x1 = -b / (2 * a);
                x2 = x1;
            }
            else
            {
                // Два различных корня
                double sqrtDiscriminant = Math.Sqrt(discriminant);

                // Выбираем формулу для минимизации ошибок округления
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

                // Убеждаемся, что корни упорядочены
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
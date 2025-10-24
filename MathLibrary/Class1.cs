using System;

namespace MathLibrary
{
    /// <summary>
    /// Основной класс математической библиотеки.
    /// Содержит методы для базовых арифметических операций и проверки чисел.
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Складывает два числа.
        /// </summary>
        /// <param name="a">Первое число</param>
        /// <param name="b">Второе число</param>
        /// <returns>Сумма двух чисел</returns>
        public static double Add(double a, double b)
        {
            // Проверка на специальные значения
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Аргументы не могут быть NaN");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Аргументы не могут быть бесконечностью");

            return a + b;
        }

        /// <summary>
        /// Вычитает второе число из первого.
        /// </summary>
        /// <param name="a">Уменьшаемое</param>
        /// <param name="b">Вычитаемое</param>
        /// <returns>Разность чисел</returns>
        public static double Subtract(double a, double b)
        {
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Аргументы не могут быть NaN");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Аргументы не могут быть бесконечностью");

            return a - b;
        }

        /// <summary>
        /// Умножает два числа.
        /// </summary>
        /// <param name="a">Первый множитель</param>
        /// <param name="b">Второй множитель</param>
        /// <returns>Произведение чисел</returns>
        public static double Multiply(double a, double b)
        {
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Аргументы не могут быть NaN");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Аргументы не могут быть бесконечностью");

            return a * b;
        }

        /// <summary>
        /// Делит первое число на второе.
        /// </summary>
        /// <param name="a">Делимое</param>
        /// <param name="b">Делитель</param>
        /// <returns>Частное чисел</returns>
        /// <exception cref="DivideByZeroException">Выбрасывается при делении на ноль</exception>
        public static double Divide(double a, double b)
        {
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Аргументы не могут быть NaN");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Аргументы не могут быть бесконечностью");

            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }

            return a / b;
        }

        /// <summary>
        /// Проверяет, является ли число простым.
        /// </summary>
        /// <param name="number">Проверяемое число</param>
        /// <returns>true, если число простое, иначе false</returns>
        /// <exception cref="ArgumentException">Выбрасывается для чисел меньше 1</exception>
        public static bool IsPrime(int number)
        {
            if (number < 1)
                throw new ArgumentException("Число должно быть положительным целым числом больше 0.", nameof(number));

            // 1 не является простым числом
            if (number == 1)
                return false;

            // 2 - единственное четное простое число
            if (number == 2)
                return true;

            // Все остальные четные числа не являются простыми
            if (number % 2 == 0)
                return false;

            // Проверяем нечетные делители до квадратного корня из числа
            int boundary = (int)Math.Sqrt(number);
            for (int i = 3; i <= boundary; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Возводит число в указанную степень.
        /// </summary>
        /// <param name="number">Основание</param>
        /// <param name="power">Показатель степени</param>
        /// <returns>Результат возведения в степень</returns>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых аргументах</exception>
        public static double Power(double number, double power)
        {
            if (double.IsNaN(number) || double.IsNaN(power))
                throw new ArgumentException("Аргументы не могут быть NaN");

            if (double.IsInfinity(number) || double.IsInfinity(power))
                throw new ArgumentException("Аргументы не могут быть бесконечностью");

            // Проверка на возведение отрицательного числа в дробную степень
            if (number < 0 && power % 1 != 0)
                throw new ArgumentException("Отрицательное число нельзя возводить в дробную степень.");

            double result = Math.Pow(number, power);

            if (double.IsNaN(result))
                throw new ArgumentException("Результат операции не является числом.");

            return result;
        }

        /// <summary>
        /// Вычисляет факториал числа.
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

            // Проверка на слишком большие числа, которые могут вызвать переполнение
            if (n > 20)
            {
                throw new OverflowException(
                    $"Факториал для числа {n} слишком велик и вызовет переполнение типа long. " +
                    "Максимальное поддерживаемое значение: 20.");
            }

            long result = 1;
            try
            {
                checked
                {
                    for (int i = 2; i <= n; i++)
                    {
                        result *= i;
                    }
                }
            }
            catch (OverflowException)
            {
                throw new OverflowException(
                    $"Произошло переполнение при вычислении факториала числа {n}. " +
                    "Максимальное поддерживаемое значение: 20.");
            }

            return result;
        }

        /// <summary>
        /// Решает квадратное уравнение ax^2 + bx + c = 0.
        /// Возвращает true, если уравнение имеет действительные корни.
        /// Корни возвращаются через out-параметры x1 и x2.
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

            // Проверка входных параметров
            if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c))
                throw new ArgumentException("Коэффициенты уравнения не могут быть NaN.");

            if (double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(c))
                throw new ArgumentException("Коэффициенты уравнения не могут быть бесконечностью.");

            // Обработка случая, когда a = 0 (линейное уравнение)
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        // 0 = 0 - бесконечное множество решений
                        throw new ArgumentException(
                            "Уравнение имеет вид 0 = 0 - бесконечное множество решений.");
                    }
                    else
                    {
                        // c ≠ 0, уравнение не имеет решений
                        throw new ArgumentException(
                            "Уравнение имеет вид константы = 0 и не имеет решений.");
                    }
                }
                else
                {
                    // Линейное уравнение: bx + c = 0
                    x1 = -c / b;
                    x2 = null;
                    return true;
                }
            }

            try
            {
                // Вычисление дискриминанта
                double discriminant = b * b - 4 * a * c;

                // Проверка на отрицательный дискриминант
                if (discriminant < 0)
                {
                    return false; // Действительных корней нет
                }
                else if (discriminant == 0)
                {
                    // Один корень (кратности 2)
                    x1 = -b / (2 * a);
                    x2 = x1;
                    return true;
                }
                else
                {
                    // Два различных корня
                    double sqrtDiscriminant = Math.Sqrt(discriminant);
                    x1 = (-b + sqrtDiscriminant) / (2 * a);
                    x2 = (-b - sqrtDiscriminant) / (2 * a);
                    return true;
                }
            }
            catch (Exception ex) when (ex is DivideByZeroException || ex is OverflowException)
            {
                throw new ArgumentException(
                    "Ошибка при вычислении корней уравнения. Проверьте коэффициенты.", ex);
            }
        }
    }
}
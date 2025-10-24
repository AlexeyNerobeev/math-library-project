# MathLibrary - Математическая библиотека на C#

MathLibrary - это простая, но мощная математическая библиотека, предоставляющая набор основных математических операций и функций для работы с числами.

## Возможности

- Базовые арифметические операции (сложение, вычитание, умножение, деление)
- Проверка чисел на простоту
- Возведение в степень
- Вычисление факториала
- Решение квадратных уравнений

## Установка

1. Добавьте ссылку на сборку MathLibrary.dll в ваш проект
2. Добавьте using-директиву в ваш код:
```csharp
using MathLibrary;
```

## Методы библиотеки

### 1. Базовые арифметические операции

#### `Add(a, b)`
Складывает два числа.

**Параметры:**
- `a` - первое число
- `b` - второе число

**Возвращает:** сумму двух чисел

**Пример:**
```csharp
double result = Calculator.Add(10, 4);
Console.WriteLine($"10 + 4 = {result}"); // Вывод: 10 + 4 = 14
```

#### `Subtract(a, b)`
Вычитает второе число из первого.

**Параметры:**
- `a` - уменьшаемое
- `b` - вычитаемое

**Возвращает:** разность чисел

**Пример:**
```csharp
double result = Calculator.Subtract(10, 4);
Console.WriteLine($"10 - 4 = {result}"); // Вывод: 10 - 4 = 6
```

#### `Multiply(a, b)`
Умножает два числа.

**Параметры:**
- `a` - первый множитель
- `b` - второй множитель

**Возвращает:** произведение чисел

**Пример:**
```csharp
double result = Calculator.Multiply(10, 4);
Console.WriteLine($"10 * 4 = {result}"); // Вывод: 10 * 4 = 40
```

#### `Divide(a, b)`
Делит первое число на второе.

**Параметры:**
- `a` - делимое
- `b` - делитель

**Возвращает:** частное чисел

**Исключения:**
- `DivideByZeroException` - если делитель равен нулю

**Пример:**
```csharp
try
{
    double result = Calculator.Divide(10, 4);
    Console.WriteLine($"10 / 4 = {result}"); // Вывод: 10 / 4 = 2.5
    
    // Деление на ноль вызовет исключение
    Calculator.Divide(10, 0);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}"); // Вывод: Ошибка: Делитель не может быть равен нулю.
}
```

### 2. `IsPrime(number)`
Проверяет, является ли число простым.

**Параметры:**
- `number` - проверяемое число

**Возвращает:** `true`, если число простое, иначе `false`

**Пример:**
```csharp
int[] numbers = { 1, 2, 3, 4, 17, 25, 97 };
foreach (int num in numbers)
{
    bool isPrime = Calculator.IsPrime(num);
    Console.WriteLine($"Число {num} является простым? -> {isPrime}");
}
// Вывод:
// Число 1 является простым? -> True
// Число 2 является простым? -> True
// Число 3 является простым? -> True
// Число 4 является простым? -> False
// Число 17 является простым? -> True
// Число 25 является простым? -> False
// Число 97 является простым? -> True
```

### 3. `Power(number, power)`
Возводит число в указанную степень.

**Параметры:**
- `number` - основание
- `power` - показатель степени

**Возвращает:** результат возведения в степень

**Пример:**
```csharp
double result1 = Calculator.Power(2, 3);
Console.WriteLine($"2 ^ 3 = {result1}"); // Вывод: 2 ^ 3 = 8

double result2 = Calculator.Power(4, 0.5);
Console.WriteLine($"4 ^ 0.5 = {result2}"); // Вывод: 4 ^ 0.5 = 2

double result3 = Calculator.Power(9, 2);
Console.WriteLine($"9 ^ 2 = {result3}"); // Вывод: 9 ^ 2 = 81
```

### 4. `Factorial(n)`
Вычисляет факториал числа.

**Параметры:**
- `n` - неотрицательное целое число

**Возвращает:** факториал числа

**Исключения:**
- `ArgumentException` - если число отрицательное

**Пример:**
```csharp
try
{
    long result1 = Calculator.Factorial(5);
    Console.WriteLine($"Факториал 5 = {result1}"); // Вывод: Факториал 5 = 120
    
    long result2 = Calculator.Factorial(0);
    Console.WriteLine($"Факториал 0 = {result2}"); // Вывод: Факториал 0 = 1
    
    // Отрицательное число вызовет исключение
    Calculator.Factorial(-1);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Ошибка при вычислении факториала: {ex.Message}");
    // Вывод: Ошибка при вычислении факториала: Факториал определен только для неотрицательных чисел.
}
```

### 5. `SolveQuadratic(a, b, c, out x1, out x2)`
Решает квадратное уравнение вида ax? + bx + c = 0.

**Параметры:**
- `a` - коэффициент при x?
- `b` - коэффициент при x
- `c` - свободный член
- `x1` - первый корень уравнения (out-параметр)
- `x2` - второй корень уравнения (out-параметр)

**Возвращает:** `true`, если уравнение имеет действительные корни, иначе `false`

**Пример:**
```csharp
// Уравнение с двумя корнями: x^2 - 5x + 6 = 0
double? root1, root2;
bool hasRealRoots = Calculator.SolveQuadratic(1, -5, 6, out root1, out root2);
Console.WriteLine($"Уравнение: x^2 - 5x + 6 = 0");
Console.WriteLine($"Имеет действительные корни: {hasRealRoots}");
if (hasRealRoots)
{
    Console.WriteLine($"Корни: x1 = {root1}, x2 = {root2}");
    // Вывод: Корни: x1 = 3, x2 = 2
}

// Уравнение с одним корнем: x^2 - 4x + 4 = 0
hasRealRoots = Calculator.SolveQuadratic(1, -4, 4, out root1, out root2);
Console.WriteLine($"\nУравнение: x^2 - 4x + 4 = 0");
Console.WriteLine($"Имеет действительные корни: {hasRealRoots}");
if (hasRealRoots)
{
    Console.WriteLine($"Корни: x1 = {root1}, x2 = {root2}");
    // Вывод: Корни: x1 = 2, x2 = 2
}

// Уравнение без действительных корней: x^2 + 1 = 0
hasRealRoots = Calculator.SolveQuadratic(1, 0, 1, out root1, out root2);
Console.WriteLine($"\nУравнение: x^2 + 1 = 0");
Console.WriteLine($"Имеет действительные корни: {hasRealRoots}");
if (!hasRealRoots)
{
    Console.WriteLine("Действительных корней нет");
    // Вывод: Действительных корней нет
}
```

## Полный пример использования

```csharp
using MathLibrary;
using System;

namespace MathLibraryClient
{
    class Program
    {
        static void Main(string[] args)
        {
            // Базовые операции
            Console.WriteLine($"Сложение: 10 + 4 = {Calculator.Add(10, 4)}");
            Console.WriteLine($"Вычитание: 10 - 4 = {Calculator.Subtract(10, 4)}");
            Console.WriteLine($"Умножение: 10 * 4 = {Calculator.Multiply(10, 4)}");
            
            try
            {
                Console.WriteLine($"Деление: 10 / 4 = {Calculator.Divide(10, 4)}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            
            // Проверка на простоту
            int[] numbers = { 2, 3, 4, 17, 25 };
            foreach (int num in numbers)
            {
                Console.WriteLine($"Число {num} простое? {Calculator.IsPrime(num)}");
            }
            
            // Дополнительные функции
            Console.WriteLine($"2^3 = {Calculator.Power(2, 3)}");
            Console.WriteLine($"Факториал 5 = {Calculator.Factorial(5)}");
            
            // Решение квадратных уравнений
            double? x1, x2;
            if (Calculator.SolveQuadratic(1, -3, 2, out x1, out x2))
            {
                Console.WriteLine($"Корни уравнения: x1 = {x1}, x2 = {x2}");
            }
        }
    }
}
```

## Примечания

- Все методы класса `Calculator` являются статическими, поэтому не требуется создание экземпляра класса
- Библиотека обрабатывает исключительные ситуации, такие как деление на ноль и отрицательные значения факториала
- Для работы с большими числами в факториале используется тип `long`
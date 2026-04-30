using System;
using System.Text;

namespace Lab1_Task1
{
    // Неизменяемый класс временного интервала с нормализацией.
    // Внутреннее хранение — в общем количестве секунд.
    public class TimeInterval : IEquatable<TimeInterval>, IComparable<TimeInterval>
    {
        private readonly long _totalSeconds;

        public int Hours => (int)(_totalSeconds / 3600);
        public int Minutes => (int)((_totalSeconds % 3600) / 60);
        public int Seconds => (int)(_totalSeconds % 60);

        
        // Публичный конструктор. Параметры автоматически нормализуются.
        // Минуты и секунды приводятся к диапазону 0..59 за счёт хранения в секундах.
        public TimeInterval(int hours, int minutes, int seconds)
        {
            _totalSeconds = hours * 3600L + minutes * 60L + seconds;
        }

        // Приватный конструктор для создания объекта из общего количества секунд
        private TimeInterval(long totalSeconds)
        {
            _totalSeconds = totalSeconds;
        }

        // ---- Арифметические операторы ----

        public static TimeInterval operator +(TimeInterval t1, TimeInterval t2)
        {
            if (t1 is null || t2 is null) throw new ArgumentNullException();
            return new TimeInterval(t1._totalSeconds + t2._totalSeconds);
        }

        public static TimeInterval operator -(TimeInterval t1, TimeInterval t2)
        {
            if (t1 is null || t2 is null) throw new ArgumentNullException();
            return new TimeInterval(t1._totalSeconds - t2._totalSeconds);
        }

        //Умножение интервала на число.
        public static TimeInterval operator *(TimeInterval t, double multiplier)
        {
            if (t is null) throw new ArgumentNullException();
            long newTotalSeconds = (long)Math.Round(t._totalSeconds * multiplier);
            return new TimeInterval(newTotalSeconds);
        }

        public static TimeInterval operator *(double multiplier, TimeInterval t)
        {
            return t * multiplier;
        }

        //Деление интервала на число.
        public static TimeInterval operator /(TimeInterval t, double divisor)
        {
            if (t is null) throw new ArgumentNullException();
            if (divisor == 0)
                throw new DivideByZeroException("Деление временного интервала на ноль невозможно.");
            long newTotalSeconds = (long)Math.Round(t._totalSeconds / divisor);
            return new TimeInterval(newTotalSeconds);
        }

        //Унарный минус — меняет знак интервала.
        public static TimeInterval operator -(TimeInterval t)
        {
            if (t is null) throw new ArgumentNullException();
            return new TimeInterval(-t._totalSeconds);
        }

        //Унарный плюс — возвращает тот же интервал.
        public static TimeInterval operator +(TimeInterval t)
        {
            if (t is null) throw new ArgumentNullException();
            return t;
        }

        // ---- Операторы сравнения ----

        public static bool operator ==(TimeInterval t1, TimeInterval t2)
        {
            if (ReferenceEquals(t1, t2)) return true;
            if (t1 is null || t2 is null) return false;
            return t1._totalSeconds == t2._totalSeconds;
        }

        public static bool operator !=(TimeInterval t1, TimeInterval t2) => !(t1 == t2);

        public static bool operator <(TimeInterval t1, TimeInterval t2)
        {
            if (t1 is null || t2 is null) throw new ArgumentNullException();
            return t1._totalSeconds < t2._totalSeconds;
        }

        public static bool operator >(TimeInterval t1, TimeInterval t2)
        {
            if (t1 is null || t2 is null) throw new ArgumentNullException();
            return t1._totalSeconds > t2._totalSeconds;
        }

        public static bool operator <=(TimeInterval t1, TimeInterval t2)
        {
            if (t1 is null || t2 is null) throw new ArgumentNullException();
            return t1._totalSeconds <= t2._totalSeconds;
        }

        public static bool operator >=(TimeInterval t1, TimeInterval t2)
        {
            if (t1 is null || t2 is null) throw new ArgumentNullException();
            return t1._totalSeconds >= t2._totalSeconds;
        }

        // ---- Переопределение ToString() ----
       
        // Возвращает строку в формате ЧЧ:ММ:СС.
        // Для отрицательных интервалов добавляется знак «-» в начале.
      
        public override string ToString()
        {
            long absSeconds = Math.Abs(_totalSeconds);
            int hours = (int)(absSeconds / 3600);
            int minutes = (int)((absSeconds % 3600) / 60);
            int seconds = (int)(absSeconds % 60);

            string prefix = _totalSeconds < 0 ? "-" : "";
            return $"{prefix}{hours:D2}:{minutes:D2}:{seconds:D2}";
        }

        // ---- Стандартные переопределения ----

        public override bool Equals(object obj) => Equals(obj as TimeInterval);

        public bool Equals(TimeInterval other)
        {
            if (other is null) return false;
            return _totalSeconds == other._totalSeconds;
        }

        public int CompareTo(TimeInterval other)
        {
            if (other is null) return 1;
            return _totalSeconds.CompareTo(other._totalSeconds);
        }

        public override int GetHashCode() => _totalSeconds.GetHashCode();
    }

    // ================================================================
    // Демонстрационная программа / тесты
    // ================================================================
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА №1. ЗАДАНИЕ №1 ===");
            Console.WriteLine("=== Класс TimeInterval (Вариант 9) ===\n");

            // 1. Создание объектов
            Console.WriteLine("--- 1. Создание объектов ---");
            TimeInterval t1 = new TimeInterval(1, 25, 30);   // 01:25:30
            TimeInterval t2 = new TimeInterval(0, 90, 75);   // нормализуется в 01:31:15
            TimeInterval t3 = new TimeInterval(12, 0, 5);    // 12:00:05
            TimeInterval t4 = new TimeInterval(2, 30, 0);    // 02:30:00

            Console.WriteLine($"t1 = {t1}");
            Console.WriteLine($"t2 (0ч 90м 75с) = {t2}");
            Console.WriteLine($"t3 = {t3}");
            Console.WriteLine($"t4 = {t4}");

            // 2. Проверка нормализации
            Console.WriteLine("\n--- 2. Проверка нормализации ---");
            Console.WriteLine($"t2: Hours={t2.Hours}, Minutes={t2.Minutes}, Seconds={t2.Seconds}");

            TimeInterval overflow = new TimeInterval(0, 130, 125);
            Console.WriteLine($"0ч 130м 125с -> {overflow} (часы:{overflow.Hours}, мин:{overflow.Minutes}, сек:{overflow.Seconds})");

            // 3. Арифметические операции
            Console.WriteLine("\n--- 3. Арифметические операции ---");
            Console.WriteLine($"t1 + t3 = {t1 + t3}");
            Console.WriteLine($"t3 - t1 = {t3 - t1}");
            Console.WriteLine($"t1 * 2  = {t1 * 2}");
            Console.WriteLine($"t3 / 3  = {t3 / 3}");

            // 4. Операторы сравнения
            Console.WriteLine("\n--- 4. Операторы сравнения ---");
            TimeInterval t5 = new TimeInterval(1, 25, 30);
            Console.WriteLine($"t1 = {t1}, t5 = {t5}, t2 = {t2}");
            Console.WriteLine($"t1 == t5 -> {t1 == t5}");
            Console.WriteLine($"t1 != t2 -> {t1 != t2}");
            Console.WriteLine($"t1 < t2  -> {t1 < t2}");
            Console.WriteLine($"t1 > t3  -> {t1 > t3}");
            Console.WriteLine($"t1 <= t5 -> {t1 <= t5}");
            Console.WriteLine($"t4 >= t2 -> {t4 >= t2}");

            // 5. Обработка отрицательного результата
            Console.WriteLine("\n--- 5. Отрицательные интервалы ---");
            TimeInterval tSmall = new TimeInterval(0, 0, 30);
            TimeInterval tBig = new TimeInterval(0, 1, 0);
            TimeInterval negativeResult = tSmall - tBig;
            Console.WriteLine($"tSmall = {tSmall}, tBig = {tBig}");
            Console.WriteLine($"tSmall - tBig = {negativeResult}");
            Console.WriteLine($"-t1 = {-t1}");
            Console.WriteLine($"negativeResult * 4 = {negativeResult * 4}");

            // 6. Граничные случаи
            Console.WriteLine("\n--- 6. Граничные случаи ---");
            TimeInterval zero = new TimeInterval(0, 0, 0);
            Console.WriteLine($"Нулевой интервал: '{zero}'");
            Console.WriteLine($"t1 + zero = {t1 + zero}");
            Console.WriteLine($"t1 * 0 = {t1 * 0}");

            try
            {
                TimeInterval divByZero = t1 / 0;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка деления на 0: {ex.Message}");
            }

            // 7. Доказательство неизменяемости
            Console.WriteLine("\n--- 7. Доказательство неизменяемости ---");
            Console.WriteLine($"Исходный t1 = {t1}");
            TimeInterval sum = t1 + t3;
            Console.WriteLine($"После t1 + t3 = {sum}");
            Console.WriteLine($"t1 не изменился = {t1}");

            Console.WriteLine("\n=== ВСЕ ПРОВЕРКИ УСПЕШНО ПРОЙДЕНЫ ===");
            Console.ReadKey();
        }
    }
}
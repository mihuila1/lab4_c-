using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Lab4.Operators;

/// <summary>
/// Время суток с точностью до минуты.
/// </summary>
public class Time
{
    private const int HoursPerDay = 24;
    private const int MinutesPerHour = 60;
    private const int MinutesPerDay = HoursPerDay * MinutesPerHour;

    private byte _hours;
    private byte _minutes;

    /// <summary>
    /// Инициализирует время 00:00.
    /// </summary>
    public Time()
    {
    }

    /// <summary>
    /// Инициализирует время заданными часами и минутами.
    /// </summary>
    /// <param name="hours">Часы (0–23).</param>
    /// <param name="minutes">Минуты (0–59).</param>
    /// <exception cref="ArgumentOutOfRangeException">Значение вне допустимого диапазона.</exception>
    public Time(byte hours, byte minutes)
    {
        Hours = hours;
        Minutes = minutes;
    }

    /// <summary>
    /// Инициализирует время копированием другого объекта.
    /// </summary>
    /// <param name="other">Копируемое время.</param>
    public Time(Time other)
    {
        ArgumentNullException.ThrowIfNull(other);

        _hours = other._hours;
        _minutes = other._minutes;
    }

    /// <summary>
    /// Получает или задаёт часы (0–23).
    /// </summary>
    public byte Hours
    {
        get => _hours;
        set
        {
            if (value >= HoursPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Часы должны быть в диапазоне 0–23.");
            }

            _hours = value;
        }
    }

    /// <summary>
    /// Получает или задаёт минуты (0–59).
    /// </summary>
    public byte Minutes
    {
        get => _minutes;
        set
        {
            if (value >= MinutesPerHour)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Минуты должны быть в диапазоне 0–59.");
            }

            _minutes = value;
        }
    }

    /// <summary>
    /// Получает количество минут, прошедших с начала суток.
    /// </summary>
    public int TotalMinutes => (Hours * MinutesPerHour) + Minutes;

    /// <summary>
    /// Пытается разобрать время в формате «ЧЧ:ММ».
    /// </summary>
    /// <param name="text">Строка для разбора.</param>
    /// <param name="result">Результат разбора.</param>
    /// <returns><see langword="true"/>, если разбор выполнен успешно.</returns>
    public static bool TryParse(string? text, [NotNullWhen(true)] out Time? result)
    {
        result = null;

        if (text is null)
        {
            return false;
        }

        string[] parts = text.Trim().Split(':');

        if (parts.Length != 2
            || !byte.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out byte hours)
            || !byte.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out byte minutes)
            || hours >= HoursPerDay
            || minutes >= MinutesPerHour)
        {
            return false;
        }

        result = new Time(hours, minutes);
        return true;
    }

    /// <summary>
    /// Вычитает время <paramref name="other"/> из текущего объекта.
    /// Если результат отрицателен, происходит переход в предыдущие сутки.
    /// </summary>
    /// <param name="other">Вычитаемое время.</param>
    /// <returns>Новый объект <see cref="Time"/>.</returns>
    public Time Subtract(Time other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return FromTotalMinutes(TotalMinutes - other.TotalMinutes);
    }

    /// <inheritdoc/>
    public override string ToString() => $"{Hours:D2}:{Minutes:D2}";

    /// <summary>
    /// Вычитает минуту (с переходом в предыдущие сутки).
    /// </summary>
    public static Time operator --(Time time)
    {
        ArgumentNullException.ThrowIfNull(time);

        return FromTotalMinutes(time.TotalMinutes - 1L);
    }

    /// <summary>
    /// Добавляет минуты к времени.
    /// </summary>
    public static Time operator +(Time time, uint minutes)
    {
        ArgumentNullException.ThrowIfNull(time);

        return FromTotalMinutes(time.TotalMinutes + (long)minutes);
    }

    /// <summary>
    /// Добавляет минуты к времени (левосторонняя форма).
    /// </summary>
    public static Time operator +(uint minutes, Time time) => time + minutes;

    /// <summary>
    /// Складывает два времени (результат приводится к суткам).
    /// </summary>
    public static Time operator +(Time left, Time right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return FromTotalMinutes(left.TotalMinutes + (long)right.TotalMinutes);
    }

    /// <summary>
    /// Явное приведение к <see cref="byte"/>: количество часов (минуты отбрасываются).
    /// </summary>
    public static explicit operator byte(Time time)
    {
        ArgumentNullException.ThrowIfNull(time);

        return time.Hours;
    }

    /// <summary>
    /// Неявное приведение к <see cref="bool"/>: <see langword="true"/>,
    /// если время отлично от 00:00.
    /// </summary>
    public static implicit operator bool(Time time)
    {
        ArgumentNullException.ThrowIfNull(time);

        return time.Hours != 0 || time.Minutes != 0;
    }

    private static Time FromTotalMinutes(long totalMinutes)
    {
        long normalized = ((totalMinutes % MinutesPerDay) + MinutesPerDay) % MinutesPerDay;

        return new Time((byte)(normalized / MinutesPerHour), (byte)(normalized % MinutesPerHour));
    }
}

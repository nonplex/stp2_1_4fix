using System;
using System.Globalization;

// по зд: Паттерн Адаптер (Adapter).
// Оба класса сделать независимыми и не абстрактными.

// Класс 1 (бывший базовый) - "Принимающая сторона"

public class Room
{
    public int ploshad;
    public double stoimost;

    // Метод вычисления 
    public double CalculateAttractiveness()
    {
        if (ploshad == 0) return 0;
        return stoimost / ploshad;
    }
}

// Класс 2 (бывший производный) - "Адаптируемый"
// У него другие поля и своя логика, но мы хотим посчитать для него
// привлекательность по формуле первого класса.
public class LuxuryRoom
{
    public int ploshad;
    public double stoimost;
    public int serviceRating; // Дополнительное поле

    public LuxuryRoom(int p, double s, int r)
    {
        ploshad = p;
        stoimost = s;
        serviceRating = r;
    }
}

// Адаптер
// по зд: Сделать адаптер для вычисления значения функции базового класса.
public class RoomAdapter
{
    // Метод принимает объект LuxuryRoom, но вычисляет результат
    // используя логику класса Room.
    public double Calculate(LuxuryRoom lux)
    {
        // 1. Создаем объект базового типа
        Room tempRoom = new Room();

        // 2. Перекладываем данные 
        tempRoom.ploshad = lux.ploshad;

        // Допустим, для адаптации мы уменьшаем стоимость, игнорируя наценку за сервис
        
        tempRoom.stoimost = lux.stoimost / (1 + lux.serviceRating * 0.1);

        // 3. Вызываем метод базового класса
        return tempRoom.CalculateAttractiveness();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Установка локализации
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        Console.WriteLine("--- Паттерн Адаптер (стиль примера) ---");

        // Объект, который нужно адаптировать
        LuxuryRoom myLux = new LuxuryRoom(50, 10000, 5); // 50м2, 10000р, рейтинг 5

        // Создаем адаптер
        RoomAdapter adapter = new RoomAdapter();

        // Вычисляем значение
        double result = adapter.Calculate(myLux);

        Console.WriteLine($"Входные данные: Люкс (50м2, 10000р, рейтинг 5)");
        Console.WriteLine($"Привлекательность (по базовой формуле через адаптер): {result:F2}");
        // Адаптер снизил цену: 10000 / 1.5 = 6666.66
        // Привлекательность: 6666.66 / 50 = 133.33

        Console.ReadKey();
    }
}

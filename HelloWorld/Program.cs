using System.Globalization;

Console.WriteLine("Добро пожаловать в анкету!");

Console.Write("Введите ваше имя: ");
string? name = Console.ReadLine();
if (name == null) return;

Console.Write("Введите вашу фамилию: ");
string? surname = Console.ReadLine();
if (surname == null) return;

Console.Write("Введите вашу группу: ");
string? group = Console.ReadLine();
if (group == null) return;

int currentYear = DateTime.Today.Year;
Console.Write("Введите ваш год рождения: ");
string? birthYearInput = Console.ReadLine();
if (birthYearInput == null) return;
if (!int.TryParse(birthYearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear) {
    Console.WriteLine("Ошибка: введите корректный год рождения.");
    return;
}

Console.Write("Введите ваш средний балл (например, 4.7 или 4,7): ");
string? gpaInput = Console.ReadLine();
if (gpaInput == null) return;
if (!double.TryParse(gpaInput.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double gpa) || !(gpa >= 0 && gpa <= 5)) {
    Console.WriteLine("Ошибка: средний балл должен быть числом от 0 до 5.");
    return;
}

int age = currentYear - birthYear;
bool isExcellent = gpa >= 4.5;
string status = isExcellent ? "Отличник" : "Хорошист";

Console.WriteLine();
Console.WriteLine("Ваша анкета");
Console.WriteLine($"Имя: {name.Trim()} {surname.Trim()}");
Console.WriteLine($"Группа: {group.Trim()}");
Console.WriteLine($"Возраст: {age} лет");
Console.WriteLine($"Средний балл: {gpa}");
Console.WriteLine($"Статус: {status}");
Console.WriteLine($"Лет до 30: {Math.Max(0, 30 - age)}");
Console.WriteLine("Нажмите Enter для выхода...");
Console.ReadLine();

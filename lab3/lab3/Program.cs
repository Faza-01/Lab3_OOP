// Створюємо масив фігур із заданими параметрами
Body[] bodies = new Body[]
{
    new Parallelepiped(2, 3, 4), // Довжина 2, ширина 3, висота 4
    new Ball(5)                  // Радіус 5
};

// Проходимося циклом і викликаємо методи
foreach (var body in bodies)
{
    Console.WriteLine($"Тип фігури: {body.GetType().Name}");
    Console.WriteLine($"Площа поверхні: {body.GetSurfaceArea():F2}");
    Console.WriteLine($"Об'єм: {body.GetVolume():F2}");
    Console.WriteLine(new string('-', 20));
}

// Щоб консоль не закрилася миттєво (якщо запускаєте не через відладчик)
Console.ReadLine();
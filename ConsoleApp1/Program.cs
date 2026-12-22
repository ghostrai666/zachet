namespace ConsoleApp1;

internal class Program
{
    static readonly LevelStorage storage = new(Directory.GetCurrentDirectory());

    static void Main()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Добавить уровень");
            Console.WriteLine("2 - Удалить уровень");
            Console.WriteLine("3 - Изменить уровень");
            Console.WriteLine("4 - выйти");
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine();

            if (choice == "1")
            {
                AddLevel();
            }
            else if (choice == "2")
            {
                DeleteLevel();
            }
            else if (choice == "3")
            {
                EditLevel();
            }
            else if (choice == "4")
            {
                break;
            }
        }
    }

    static void AddLevel()
    {
        Console.Write("Введите ширину: ");
        int width = int.Parse(Console.ReadLine()!);

        Console.Write("Введите высоту: ");
        int height = int.Parse(Console.ReadLine()!);

        Console.Write("Введите название: ");
        string name = Console.ReadLine()!;


        storage.Save(new Level(name, width, height));

        Console.WriteLine("Уровень создан");
    }

    static void DeleteLevel()
    {
        var names = storage.GetNames();

        for (var i = 0; i < names.Length; i++)
            Console.WriteLine($"{i + 1} - {names[i]}");

        Console.Write("Введите номер уровня: ");
        int number = int.Parse(Console.ReadLine()!);

        storage.Delete(names[number - 1]);

        Console.WriteLine("Уровень удалён");
    }

    static void EditLevel()
    {
        var names = storage.GetNames();

        for (var i = 0; i < names.Length; i++)
            Console.WriteLine($"{i + 1} - {names[i]}");

        Console.Write("Введите номер уровня: ");
        int number = int.Parse(Console.ReadLine()!);
        var level = storage.Load(names[number - 1]);

        while (true)
        {
            for (var i = level.Height - 1; i >= 0; i--)
            {
                for (var j = 0; j < level.Width; j++)
                    Console.Write(level.GetCell(j, i));

                Console.WriteLine();
            }

            Console.Write("Введите x: ");
            int x = int.Parse(Console.ReadLine()!);

            Console.Write("Введите y: ");
            int y = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Символы: . - пусто, # - стена, @ - игрок, $ - ящик");
            Console.Write("Введите символ: ");

            char symbol = char.Parse(Console.ReadLine()!);

            level.SetCell(x - 1, y - 1, symbol);
            storage.Save(level);



            Console.Write("Продолжить? 1 - да, 0 - нет: ");

            if (Console.ReadLine() == "0")
            {
                break;
            }
        }
    }
}

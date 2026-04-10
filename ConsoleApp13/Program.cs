using System;

class Program
{
    static void Main()
    {
        // Задание 1
        try
        {
            Console.WriteLine("1 - 10 -> 2");
            Console.WriteLine("2 - 2 -> 10");
            int choice = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите число:");
            string input = Console.ReadLine();

            if (choice == 1)
            {
                int num = int.Parse(input);
                Console.WriteLine(Convert.ToString(num, 2));
            }
            else if (choice == 2)
            {
                int num = Convert.ToInt32(input, 2);
                Console.WriteLine(num);
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Ошибка ввода или переполнение");
        }

        // Задание 2
        try
        {
            Passport p = new Passport("AA123456", "Ivan Ivanov", DateTime.Parse("2020-01-01"));
            p.Print();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

// Задание 2
class Passport
{
    string number;
    string name;
    DateTime date;

    public Passport(string number, string name, DateTime date)
    {
        if (string.IsNullOrEmpty(number))
            throw new Exception("Неверный номер");

        if (string.IsNullOrEmpty(name))
            throw new Exception("Неверное имя");

        if (date > DateTime.Now)
            throw new Exception("Неверная дата");

        this.number = number;
        this.name = name;
        this.date = date;
    }

    public void Print()
    {
        Console.WriteLine(number);
        Console.WriteLine(name);
        Console.WriteLine(date.ToShortDateString());
    }
}
using System;

class Employee
{
    private string organization;
    private string position;
    private double experience;
    private string name;
    private char gender;
    private int age;
    private double salary;
    private static int count = 0;

    // Конструктор с параметрами
    public Employee(string org, string pos, double exp,
                    string n, char g, int a, double sal)
    {
        organization = org;
        position = pos;
        experience = exp;
        name = n;
        gender = g;
        age = a;
        salary = sal;
        count++;
    }

    // Конструктор по умолчанию
    public Employee()
    {
        organization = "Не указано";
        position = "Не указана";
        experience = 0.0;
        name = "Не указано";
        gender = 'М';
        age = 0;
        salary = 0.0;
        count++;
    }

    // Деструктор (финализатор)
    ~Employee()
    {
        count--;
    }

    // Геттеры
    public string Organization => organization;
    public string Position => position;
    public double Experience => experience;
    public double Salary => salary;
    public int Age => age;
    public string Name => name;

    // Изменение должности
    public void SetPosition(string newPosition)
    {
        position = newPosition;
    }

    // Начисление зарплаты
    public void AddSalary(double amount)
    {
        if (amount > 0)
            salary += amount;
    }

    // Вывод личных данных
    public void ShowPersonalData()
    {
        Console.WriteLine($"  ФИО:     {name}");
        Console.WriteLine($"  Пол:     {gender}");
        Console.WriteLine($"  Возраст: {age}");
    }

    // Вывод полной информации
    public void ShowFullInfo()
    {
        Console.WriteLine("--------------------------------");
        ShowPersonalData();
        Console.WriteLine($"  Организация: {organization}");
        Console.WriteLine($"  Должность:   {position}");
        Console.WriteLine($"  Стаж:        {experience} лет");
        Console.WriteLine($"  На счёте:    {salary} руб.");
        Console.WriteLine("--------------------------------");
    }

    // Статические методы
    public static int GetCount() => count;
    public static void ShowCount()
    {
        Console.WriteLine($"Количество сотрудников: {count}");
    }

    // Методы сравнения по разным критериям
    public int CompareByExperience(Employee other)
    {
        return this.experience.CompareTo(other.experience);
    }

    public int CompareBySalary(Employee other)
    {
        return this.salary.CompareTo(other.salary);
    }

    public int CompareByAge(Employee other)
    {
        return this.age.CompareTo(other.age);
    }

    public override bool Equals(object obj)
    {
        if (obj is Employee other)
            return this == other;
        return false;
    }

    public override int GetHashCode()
    {
        return salary.GetHashCode();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("========================================");
        Console.WriteLine("       СИСТЕМА УЧЁТА СОТРУДНИКОВ        ");
        Console.WriteLine("========================================\n");

        // ===== 1. СТАТИЧЕСКИЙ МАССИВ (3 сотрудника) =====
        Console.WriteLine(">>> Создание СТАТИЧЕСКОГО массива (3 сотрудника)...");
        Employee[] staticArr = new Employee[3];
        staticArr[0] = new Employee("Google", "Программист", 5.0, "Иванов Иван Иванович", 'М', 30, 50000);
        staticArr[1] = new Employee("Яндекс", "Аналитик", 3.5, "Петрова Анна Сергеевна", 'Ж', 27, 45000);
        staticArr[2] = new Employee("Сбербанк", "Менеджер", 7.0, "Сидоров Пётр Алексеевич", 'М', 35, 60000);
        Employee.ShowCount();
        Console.WriteLine();

        // ===== 2. ДИНАМИЧЕСКИЙ МАССИВ (2 сотрудника) =====
        Console.WriteLine(">>> Создание ДИНАМИЧЕСКОГО массива (2 сотрудника)...");
        Employee[] dynamicArr = new Employee[2];
        dynamicArr[0] = new Employee("VK", "Тестировщик", 2.0, "Кузнецова Мария Дмитриевна", 'Ж', 24, 40000);
        dynamicArr[1] = new Employee("Mail.ru", "Дизайнер", 4.0, "Фёдоров Дмитрий Олегович", 'М', 29, 55000);
        Employee.ShowCount();
        Console.WriteLine();

        // ===== ИНТЕРАКТИВНОЕ МЕНЮ =====
        int choice;
        do
        {
            Console.WriteLine();
            Console.WriteLine("================ МЕНЮ ================");
            Console.WriteLine("1. Показать всех сотрудников (стат. массив)");
            Console.WriteLine("2. Показать всех сотрудников (дин. массив)");
            Console.WriteLine("3. Показать количество сотрудников");
            Console.WriteLine("4. Изменить должность сотрудника");
            Console.WriteLine("5. Начислить зарплату сотруднику");
            Console.WriteLine("6. Показать личные данные сотрудника");
            Console.WriteLine("7. Получить информацию о конкретном сотруднике");
            Console.WriteLine("8. Сравнить двух сотрудников");
            Console.WriteLine("0. Выход");
            Console.WriteLine("======================================");
            Console.Write("Выберите действие: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Ошибка! Введите число.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- СТАТИЧЕСКИЙ МАССИВ ---");
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"Сотрудник #{i + 1}:");
                        staticArr[i].ShowFullInfo();
                    }
                    break;

                case 2:
                    Console.WriteLine("\n--- ДИНАМИЧЕСКИЙ МАССИВ ---");
                    for (int i = 0; i < 2; i++)
                    {
                        Console.WriteLine($"Сотрудник #{i + 1}:");
                        dynamicArr[i].ShowFullInfo();
                    }
                    break;

                case 3:
                    Console.WriteLine();
                    Employee.ShowCount();
                    break;

                case 4:
                    Console.Write("Какой массив? (1 - статический, 2 - динамический): ");
                    int arrType = int.Parse(Console.ReadLine());
                    Console.Write("Номер сотрудника (начиная с 1): ");
                    int idx = int.Parse(Console.ReadLine());
                    Console.Write("Введите новую должность: ");
                    string newPos = Console.ReadLine();

                    if (arrType == 1 && idx >= 1 && idx <= 3)
                    {
                        staticArr[idx - 1].SetPosition(newPos);
                        Console.WriteLine("Должность изменена!");
                    }
                    else if (arrType == 2 && idx >= 1 && idx <= 2)
                    {
                        dynamicArr[idx - 1].SetPosition(newPos);
                        Console.WriteLine("Должность изменена!");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: неверный индекс!");
                    }
                    break;

                case 5:
                    Console.Write("Какой массив? (1 - статический, 2 - динамический): ");
                    arrType = int.Parse(Console.ReadLine());
                    Console.Write("Номер сотрудника (начиная с 1): ");
                    idx = int.Parse(Console.ReadLine());
                    Console.Write("Сумма для начисления: ");
                    double amount = double.Parse(Console.ReadLine());

                    if (arrType == 1 && idx >= 1 && idx <= 3)
                    {
                        staticArr[idx - 1].AddSalary(amount);
                        Console.WriteLine($"Зарплата начислена! Текущий баланс: {staticArr[idx - 1].Salary}");
                    }
                    else if (arrType == 2 && idx >= 1 && idx <= 2)
                    {
                        dynamicArr[idx - 1].AddSalary(amount);
                        Console.WriteLine($"Зарплата начислена! Текущий баланс: {dynamicArr[idx - 1].Salary}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: неверный индекс!");
                    }
                    break;

                case 6:
                    Console.Write("Какой массив? (1 - статический, 2 - динамический): ");
                    arrType = int.Parse(Console.ReadLine());
                    Console.Write("Номер сотрудника (начиная с 1): ");
                    idx = int.Parse(Console.ReadLine());

                    if (arrType == 1 && idx >= 1 && idx <= 3)
                    {
                        Console.WriteLine($"\nЛичные данные сотрудника #{idx}:");
                        staticArr[idx - 1].ShowPersonalData();
                    }
                    else if (arrType == 2 && idx >= 1 && idx <= 2)
                    {
                        Console.WriteLine($"\nЛичные данные сотрудника #{idx}:");
                        dynamicArr[idx - 1].ShowPersonalData();
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: неверный индекс!");
                    }
                    break;

                case 7:
                    Console.Write("Какой массив? (1 - статический, 2 - динамический): ");
                    arrType = int.Parse(Console.ReadLine());
                    Console.Write("Номер сотрудника (начиная с 1): ");
                    idx = int.Parse(Console.ReadLine());

                    if (arrType == 1 && idx >= 1 && idx <= 3)
                    {
                        Console.WriteLine();
                        Console.WriteLine($"Организация: {staticArr[idx - 1].Organization}");
                        Console.WriteLine($"Должность:   {staticArr[idx - 1].Position}");
                        Console.WriteLine($"Стаж:        {staticArr[idx - 1].Experience} лет");
                        Console.WriteLine($"На счёте:    {staticArr[idx - 1].Salary} руб.");
                    }
                    else if (arrType == 2 && idx >= 1 && idx <= 2)
                    {
                        Console.WriteLine();
                        Console.WriteLine($"Организация: {dynamicArr[idx - 1].Organization}");
                        Console.WriteLine($"Должность:   {dynamicArr[idx - 1].Position}");
                        Console.WriteLine($"Стаж:        {dynamicArr[idx - 1].Experience} лет");
                        Console.WriteLine($"На счёте:    {dynamicArr[idx - 1].Salary} руб.");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: неверный индекс!");
                    }
                    break;

                case 8:
                    Console.WriteLine("\n--- СРАВНЕНИЕ СОТРУДНИКОВ ---");

                    // Выбор критерия сравнения
                    Console.WriteLine("Выберите критерий сравнения:");
                    Console.WriteLine("1. По стажу");
                    Console.WriteLine("2. По зарплате");
                    Console.WriteLine("3. По возрасту");
                    Console.Write("Ваш выбор: ");
                    int criterion = int.Parse(Console.ReadLine());

                    Console.Write("Какой массив для первого сотрудника? (1 - статический, 2 - динамический): ");
                    int arrType1 = int.Parse(Console.ReadLine());
                    Console.Write("Номер первого сотрудника (начиная с 1): ");
                    int idx1 = int.Parse(Console.ReadLine());

                    Console.Write("Какой массив для второго сотрудника? (1 - статический, 2 - динамический): ");
                    int arrType2 = int.Parse(Console.ReadLine());
                    Console.Write("Номер второго сотрудника (начиная с 1): ");
                    int idx2 = int.Parse(Console.ReadLine());

                    Employee emp1 = null;
                    Employee emp2 = null;

                    // Получаем первого сотрудника
                    if (arrType1 == 1 && idx1 >= 1 && idx1 <= 3)
                        emp1 = staticArr[idx1 - 1];
                    else if (arrType1 == 2 && idx1 >= 1 && idx1 <= 2)
                        emp1 = dynamicArr[idx1 - 1];

                    // Получаем второго сотрудника
                    if (arrType2 == 1 && idx2 >= 1 && idx2 <= 3)
                        emp2 = staticArr[idx2 - 1];
                    else if (arrType2 == 2 && idx2 >= 1 && idx2 <= 2)
                        emp2 = dynamicArr[idx2 - 1];

                    if (emp1 == null || emp2 == null)
                    {
                        Console.WriteLine("Ошибка: неверный индекс сотрудника!");
                        break;
                    }

                    Console.WriteLine();
                    Console.WriteLine($"Первый сотрудник: {emp1.Name} ({emp1.Organization} - {emp1.Position})");
                    Console.WriteLine($"Второй сотрудник: {emp2.Name} ({emp2.Organization} - {emp2.Position})");
                    Console.WriteLine();

                    int compareResult = 0;
                    string criteriaName = "";

                    switch (criterion)
                    {
                        case 1:
                            compareResult = emp1.CompareByExperience(emp2);
                            criteriaName = "стаж";
                            Console.WriteLine($"Стаж первого: {emp1.Experience} лет");
                            Console.WriteLine($"Стаж второго: {emp2.Experience} лет");
                            break;
                        case 2:
                            compareResult = emp1.CompareBySalary(emp2);
                            criteriaName = "оклад";
                            Console.WriteLine($"Зарплата первого: {emp1.Salary} руб.");
                            Console.WriteLine($"Зарплата второго: {emp2.Salary} руб.");
                            break;
                        case 3:
                            compareResult = emp1.CompareByAge(emp2);
                            criteriaName = "возраст";
                            Console.WriteLine($"Возраст первого: {emp1.Age} лет");
                            Console.WriteLine($"Возраст второго: {emp2.Age} лет");
                            break;
                        default:
                            Console.WriteLine("Неверный критерий!");
                            break;
                    }

                    if (compareResult > 0)
                        Console.WriteLine($"Результат: ПЕРВЫЙ сотрудник имеет БОЛЬШИЙ {criteriaName}");
                    else if (compareResult < 0)
                        Console.WriteLine($"Результат: ВТОРОЙ сотрудник имеет БОЛЬШИЙ {criteriaName}");
                    else
                        Console.WriteLine($"Результат: {criteriaName} сотрудников ОДИНАКОВЫЙ");
                    break;

                case 0:
                    Console.WriteLine("\n>>> Программа завершена.");
                    break;

                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }

        } while (choice != 0);
    }
}
using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        BankAccount account = new BankAccount(0);

        bool running = true;

        while (running)
        {
            Console.WriteLine("Баланс: " + account);
            Console.WriteLine("1 - Поповнити рахунок");
            Console.WriteLine("2 - Зняти гроші");
            Console.WriteLine("3 - Депозит");
            Console.WriteLine("4 - Кредит");
            Console.WriteLine("0 - Вихід");

            int choice = int.Parse(Console.ReadLine());

            try
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("Введіть суму поповнення: ");
                        decimal add = decimal.Parse(Console.ReadLine());

                        if (add > 0)
                            account = account.Add(new BankAccount(add));
                        break;

                    case 2:
                        Console.Write("Введіть суму зняття: ");
                        decimal money = decimal.Parse(Console.ReadLine());

                        if (money > 0)
                            account = account.Subtract(new BankAccount(money));
                        break;

                    case 3:
                        Console.Write("Відсоток депозиту: ");
                        decimal percent = decimal.Parse(Console.ReadLine());

                        if (percent >= 0)
                        {
                            BankAccount deposit = account.Multiply(
                                new BankAccount(1 + percent / 100));

                            Console.WriteLine("Сума через рік: " + deposit);
                        }
                        break;

                    case 4:
                        Console.Write("Сума кредиту: ");
                        decimal credit = decimal.Parse(Console.ReadLine());

                        Console.Write("Кількість місяців: ");
                        int months = int.Parse(Console.ReadLine());

                        if (credit > 0 && months >= 0)
                        {
                            BankAccount loan = new BankAccount(credit);

                            BankAccount payment = loan.Divide(
                                new BankAccount(months));

                            Console.WriteLine("Платіж за місяць: " + payment);
                        }
                        break;

                    case 0:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Неправильний вибір!");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
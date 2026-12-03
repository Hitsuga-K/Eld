using System;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Адрес сервера (Enter — 127.0.0.1): ");
            string address = Console.ReadLine();
            if (address == "") address = "127.0.0.1";

            Console.Write("Логин: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            CurrencyClient client = new CurrencyClient();
            try
            {
                string answer = client.Connect(address, 5000, login, password);
                if (answer != "OK")
                {
                    Console.WriteLine(answer);
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Подключение установлено.");
                Console.WriteLine("Введите две валюты через пробел, например USD EUR.");
                Console.WriteLine("Доступны USD, EUR и RUB. Для выхода введите exit.");
                while (client.Connected)
                {
                    Console.Write("Валюты: ");
                    string request = Console.ReadLine();
                    if (request == null || request.ToLower() == "exit") break;

                    bool limitReached;
                    string result = client.GetRate(request, out limitReached);
                    Console.WriteLine(result);
                    if (limitReached)
                    {
                        Console.WriteLine("Достигнут лимит запросов. Подключитесь снова через минуту.");
                        break;
                    }
                }
            }
            catch (Exception error)
            {
                Console.WriteLine("Ошибка: " + error.Message);
            }
            finally
            {
                client.Disconnect();
                Console.WriteLine("Соединение закрыто.");
                Console.ReadKey();
            }
        }
    }
}

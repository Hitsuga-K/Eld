using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CurrencyServer server = new CurrencyServer();
            server.Start();

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("СЕРВЕР КУРСА ВАЛЮТ");
                Console.WriteLine("1 — изменить ограничения");
                Console.WriteLine("2 — добавить логин и пароль");
                Console.WriteLine("3 — показать состояние сервера");
                Console.WriteLine("4 — выключить сервер");
                Console.Write("Выберите пункт: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Максимум запросов за одно подключение: ");
                    int requests;
                    if (int.TryParse(Console.ReadLine(), out requests) && requests > 0)
                        server.SetMaxRequests(requests);

                    Console.Write("Максимум одновременных подключений: ");
                    int connections;
                    if (int.TryParse(Console.ReadLine(), out connections) && connections > 0)
                        server.SetMaxConnections(connections);
                }
                else if (choice == "2")
                {
                    Console.Write("Новый логин: ");
                    string login = Console.ReadLine();
                    Console.Write("Новый пароль: ");
                    string password = Console.ReadLine();
                    Console.WriteLine(server.AddUser(login, password));
                }
                else if (choice == "3")
                {
                    Console.WriteLine(server.GetStatus());
                }
                else if (choice == "4")
                {
                    running = false;
                }
            }

            server.Stop();
            Console.WriteLine("Сервер остановлен.");
        }
    }
}

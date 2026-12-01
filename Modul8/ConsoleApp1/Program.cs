
using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Threading;

namespace ConsoleApp1
{
    internal class Program
    {
        static string[] recipes =
        {
            "Омлет",
            "Курица с картофелем",
            "Салат",
            "Блины",
            "Бутерброды"
        };

        static string[][] products =
        {
            new string[] { "яйца", "молоко", "сыр" },
            new string[] { "курица", "картофель", "лук" },
            new string[] { "помидоры", "огурцы", "сыр" },
            new string[] { "мука", "молоко", "яйца" },
            new string[] { "хлеб", "сыр", "колбаса" }
        };

        static string[] instructions =
        {
            "Взбейте яйца с молоком, добавьте сыр и обжарьте на сковороде.",
            "Нарежьте курицу и картофель, добавьте лук и запекайте в духовке.",
            "Нарежьте помидоры и огурцы, добавьте сыр и перемешайте.",
            "Смешайте муку, молоко и яйца. Обжарьте тесто на сковороде.",
            "Нарежьте хлеб, добавьте сыр и колбасу."
        };

        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Any, 5000);

            server.Start();

            Console.WriteLine("Сервер запущен!");
            Console.WriteLine("Ожидание клиентов...");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();

                Console.WriteLine("Клиент подключился!");

                Thread thread = new Thread(() => ClientWork(client));

                thread.Start();
            }
        }

        static void ClientWork(TcpClient client)
        {
            NetworkStream stream = client.GetStream();

            StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);

            writer.AutoFlush = true;

            int requestCount = 0;

            DateTime startTime = DateTime.Now;

            while (true)
            {
                string request = reader.ReadLine();

                if (request == null)
                {
                    break;
                }

                if (request.ToLower() == "exit")
                {
                    break;
                }

                if ((DateTime.Now - startTime).TotalHours >= 1)
                {
                    requestCount = 0;
                    startTime = DateTime.Now;
                }

                if (requestCount >= 10)
                {
                    writer.WriteLine("Вы превысили лимит запросов! Попробуйте через час.");
                    writer.WriteLine("END");

                    continue;
                }

                requestCount++;

                Console.WriteLine("Получен запрос: " + request);

                string[] searchProducts = request.ToLower().Split(',');

                bool found = false;

                for (int i = 0; i < searchProducts.Length; i++)
                {
                    searchProducts[i] = searchProducts[i].Trim();
                }

                for (int i = 0; i < recipes.Length; i++)
                {
                    bool match = true;

                    for (int j = 0; j < searchProducts.Length; j++)
                    {
                        bool productFound = false;

                        for (int k = 0; k < products[i].Length; k++)
                        {
                            if (searchProducts[j] == products[i][k])
                            {
                                productFound = true;
                            }
                        }

                        if (!productFound)
                        {
                            match = false;
                        }
                    }

                    if (match)
                    {
                        found = true;

                        writer.WriteLine("Рецепт: " + recipes[i]);

                        writer.WriteLine(
                            "Продукты: " + string.Join(", ", products[i])
                        );

                        writer.WriteLine(
                            "Приготовление: " + instructions[i]
                        );

                    }
                }

                if (!found)
                {
                    writer.WriteLine("Рецепты с такими продуктами не найдены.");
                }

                writer.WriteLine("Запросов осталось: " + (10 - requestCount));

                writer.WriteLine("END");
            }

            client.Close();

            Console.WriteLine("Клиент отключился.");
        }
    }
}

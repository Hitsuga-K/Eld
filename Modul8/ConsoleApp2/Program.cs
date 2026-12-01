
using System;
using System.Net.Sockets;
using System.IO;
using System.Text;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpClient client = new TcpClient();

            client.Connect("127.0.0.1", 5000);

            Console.WriteLine("Подключение к серверу установлено!");

            NetworkStream stream = client.GetStream();

            StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);

            writer.AutoFlush = true;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Введите список продуктов через запятую:");
                Console.WriteLine("Для выхода введите exit");

                string message = Console.ReadLine();

                if (message == null || message.ToLower() == "exit")
                {
                    writer.WriteLine("exit");
                    break;
                }

                writer.WriteLine(message);

                Console.WriteLine();
                Console.WriteLine("Ответ сервера:");

                string answer;

                while ((answer = reader.ReadLine()) != null)
                {
                    if (answer == "END")
                    {
                        break;
                    }

                    Console.WriteLine(answer);
                }

                if (answer == null)
                {
                    break;
                }
            }

            client.Close();

            Console.WriteLine("Соединение закрыто.");

            Console.ReadKey();
        }
    }
}

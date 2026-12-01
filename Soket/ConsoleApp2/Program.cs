using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Введите текст для шифрования:");
                Console.WriteLine("Для выхода введите `");

                string message = Console.ReadLine();

                if (message == "`")
                {
                    break;
                }

                Console.WriteLine("Введите сдвиг:");

                int shift;

                if (!int.TryParse(Console.ReadLine(), out shift))
                {
                    Console.WriteLine("Введите число!");
                    continue;
                }

                Socket client = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp
                );

                client.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000));

                string data = shift + "\n" + message;

                byte[] buffer = Encoding.UTF8.GetBytes(data);

                client.Send(buffer);

                byte[] answer = new byte[1024];

                int count = client.Receive(answer);

                string encrypted = Encoding.UTF8.GetString(answer, 0, count);

                Console.WriteLine("Зашифрованный текст: " + encrypted);

                client.Close();

                Console.WriteLine();
            }

            Console.WriteLine("Программа завершена.");
            Console.ReadKey();
        }
    }
}



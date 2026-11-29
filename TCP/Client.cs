using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp1
{
    internal class CurrencyClient
    {
        public void Start(string host, int port, string name, string password)
        {
            try
            {
                TcpClient client = new TcpClient();
                client.Connect(host, port);

                NetworkStream stream = client.GetStream();
                StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);
                writer.AutoFlush = true;

                string answer = reader.ReadLine();
                if (answer == "BUSY")
                {
                    Console.WriteLine("Сервер занят. Попробуйте подключиться позже.");
                    client.Close();
                    return;
                }

                writer.WriteLine(name + "|" + password);
                answer = reader.ReadLine();
                if (answer == "BAD_LOGIN")
                {
                    Console.WriteLine("Неверное имя или пароль.");
                    client.Close();
                    return;
                }
                if (answer != "OK")
                {
                    if (answer != null && answer.StartsWith("WAIT|"))
                        Console.WriteLine("Попробуйте снова через " + answer.Split('|')[1] + " секунд.");
                    client.Close();
                    return;
                }

                Console.WriteLine("Введите две валюты, например USD EUR. Для выхода введите EXIT.");
                while (true)
                {
                    Console.Write("> ");
                    string request = Console.ReadLine();
                    if (request == null || request.ToUpper() == "EXIT")
                    {
                        writer.WriteLine("EXIT");
                        break;
                    }

                    writer.WriteLine(request);
                    answer = reader.ReadLine();
                    if (answer == null) break;

                    if (answer.StartsWith("RATE|"))
                    {
                        string[] parts = answer.Split('|');
                        Console.WriteLine("1 " + parts[1] + " = " + parts[3] + " " + parts[2]);
                        string status = reader.ReadLine();
                        if (status == "LIMIT")
                        {
                            Console.WriteLine("Лимит запросов достигнут. Попробуйте через минуту.");
                            break;
                        }
                    }
                    else if (answer == "ERROR")
                    {
                        Console.WriteLine("Неизвестная валюта. Пример: USD EUR");
                    }
                }

                reader.Dispose();
                writer.Dispose();
                client.Close();
            }
            catch (SocketException)
            {
                Console.WriteLine("Не удалось подключиться к серверу.");
            }
            catch (IOException)
            {
                Console.WriteLine("Соединение с сервером закрыто.");
            }
        }
    }
}

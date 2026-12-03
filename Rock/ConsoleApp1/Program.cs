using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        static string[] figures = { "Камень", "Ножницы", "Бумага" };
        static Random random = new Random();
        static Player waitingPlayer = null;

        static void Main(string[] args)
        {
            Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            server.Bind(new IPEndPoint(IPAddress.Any, 5000));
            server.Listen(10);

            while (true)
            {
                Console.WriteLine("Ожидаю клиента...");
                Socket socket = server.Accept();
                Player player = new Player();
                player.socket = socket;
                player.mode = ReceiveText(socket);
                player.name = ReceiveText(socket);
                player.games = int.Parse(ReceiveText(socket));
                Console.WriteLine("Подключился игрок " + player.name);

                if (player.mode == "HH")
                {
                    if (waitingPlayer == null)
                    {
                        waitingPlayer = player;
                        SendText(socket, "Ждём второго игрока...");
                    }
                    else
                    {
                        int games = Math.Min(player.games, waitingPlayer.games);
                        PlayMatch(waitingPlayer, player, games, "Человек-человек");
                        waitingPlayer = null;
                    }
                }
                else if (player.mode == "HC")
                {
                    PlayMatch(player, null, player.games, "Человек-компьютер");
                }
                else
                {
                    PlayMatch(player, null, player.games, "Компьютер-компьютер");
                }
            }
        }

        static void PlayMatch(Player first, Player second, int games, string mode)
        {
            if (games < 1) games = 1;
            if (games > 10) games = 10;
            int firstWins = 0, secondWins = 0, draws = 0;
            int[] figureCounts = new int[3];
            SendBoth(first, second, "Режим: " + mode + ". Матч из " + games + " игр.");

            for (int game = 1; game <= games; game++)
            {
                DateTime start = DateTime.Now;
                int firstScore = 0, secondScore = 0;
                SendBoth(first, second, "Игра " + game + " из " + games + " началась.");

                for (int round = 1; round <= 5; round++)
                {
                    SendBoth(first, second, "Счёт " + firstScore + ":" + secondScore + ". Раунд " + round + " из 5.");
                    string firstMove;
                    string secondMove;

                    if (mode == "Компьютер-компьютер")
                    {
                        firstMove = RandomFigure();
                        secondMove = RandomFigure();
                    }
                    else
                    {
                        firstMove = GetMove(first);
                        if (firstMove == "S") { Forfeit(first, second, true); return; }
                        if (firstMove == "D")
                        {
                            if (AskDraw(second)) { firstScore = secondScore; break; }
                            SendText(first.socket, "Ничья отклонена.");
                            round--;
                            continue;
                        }

                        if (second == null)
                        {
                            secondMove = RandomFigure();
                        }
                        else
                        {
                            secondMove = GetMove(second);
                            if (secondMove == "S") { Forfeit(first, second, false); return; }
                            if (secondMove == "D")
                            {
                                if (AskDraw(first)) { firstScore = secondScore; break; }
                                SendText(second.socket, "Ничья отклонена.");
                                round--;
                                continue;
                            }
                        }
                    }

                    int a = Array.IndexOf(figures, firstMove);
                    int b = Array.IndexOf(figures, secondMove);
                    figureCounts[a]++;
                    figureCounts[b]++;
                    string result = WhoWins(a, b);
                    if (result == "A") firstScore++;
                    if (result == "B") secondScore++;
                    string otherName = second == null ? "Компьютер" : second.name;
                    string resultText = result == "A" ? first.name + " выиграл раунд" : result == "B" ? otherName + " выиграл раунд" : "Ничья в раунде";
                    SendBoth(first, second, "" + first.name + " выбрал " + firstMove + ", " + otherName + " выбрал " + secondMove + ". " + resultText + ".");
                }

                string gameResult;
                if (firstScore > secondScore) { firstWins++; gameResult = first.name + " выиграл игру"; }
                else if (firstScore < secondScore) { secondWins++; gameResult = (second == null ? "Компьютер" : second.name) + " выиграл игру"; }
                else { draws++; gameResult = "Ничья"; }
                int seconds = (int)(DateTime.Now - start).TotalSeconds;
                SendBoth(first, second, "Игра завершена: " + gameResult + ". Счёт раундов " + firstScore + ":" + secondScore + ". Время: " + seconds + " сек.");
            }

            string matchResult = firstWins > secondWins ? first.name + " выиграл матч" : firstWins < secondWins ? (second == null ? "Компьютер" : second.name) + " выиграл матч" : "Ничья в матче";
            int popular = 0, unpopular = 0;
            for (int i = 1; i < 3; i++)
            {
                if (figureCounts[i] > figureCounts[popular]) popular = i;
                if (figureCounts[i] < figureCounts[unpopular]) unpopular = i;
            }
            SendBoth(first, second, "ИТОГ МАТЧА: " + matchResult + ". Победы: " + firstWins + ":" + secondWins + ", ничьи: " + draws + ". Популярная фигура: " + figures[popular] + ". Непопулярная: " + figures[unpopular] + ".");
            SendBoth(first, second, "END");
            first.socket.Close();
            if (second != null) second.socket.Close();
        }

        static string GetMove(Player player)
        {
            while (true)
            {
                SendText(player.socket, "PICK|Выберите: 1-Камень, 2-Ножницы, 3-Бумага. D-ничья, S-сдаться.");
                string answer = ReceiveText(player.socket).ToUpper();
                if (answer == "D" || answer == "S") return answer;
                int number;
                if (int.TryParse(answer, out number) && number >= 1 && number <= 3) return figures[number - 1];
                SendText(player.socket, "Введите число от 1 до 3, D или S.");
            }
        }

        static bool AskDraw(Player player)
        {
            if (player == null) return false;
            SendText(player.socket, "DRAW|Другой игрок предложил ничью. Принять? y/n");
            return ReceiveText(player.socket).ToLower() == "y";
        }

        static void Forfeit(Player first, Player second, bool firstGaveUp)
        {
            string loser = firstGaveUp ? first.name : second.name;
            string winner = firstGaveUp ? (second == null ? "Компьютер" : second.name) : first.name;
            SendBoth(first, second, "" + loser + " сдался. Победитель: " + winner + ".");
            SendBoth(first, second, "END");
            first.socket.Close();
            if (second != null) second.socket.Close();
        }

        static string WhoWins(int a, int b)
        {
            if (a == b) return "T";
            bool wins = (a == 0 && b == 1) || (a == 1 && b == 2) || (a == 2 && b == 0);
            return wins ? "A" : "B";
        }

        static string RandomFigure() { return figures[random.Next(3)]; }
        static void SendBoth(Player a, Player b, string text) { SendText(a.socket, text); if (b != null) SendText(b.socket, text); }
        static void SendText(Socket socket, string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text + "\n");
            socket.Send(data);
        }
        static string ReceiveText(Socket socket)
        {
            byte[] oneByte = new byte[1];
            byte[] data = new byte[4096];
            int count = 0;
            while (true)
            {
                int received = socket.Receive(oneByte);
                if (received == 0) return "";
                if (oneByte[0] == 10) break;
                if (oneByte[0] != 13 && count < data.Length) data[count++] = oneByte[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }

        class Player
        {
            public Socket socket;
            public string name;
            public string mode;
            public int games;
        }
    }
}

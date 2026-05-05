using System;
using System.Text;
using System.Threading;

class Cassino
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string[] emoji = { " 💲 ", " 7️ ", " 🍀 ", " 🍒 ", " 🍇 ", " 💎 " };
        Random random = new Random();

            Console.WriteLine("==========================================");
            Console.WriteLine("\n=== 🎰 CASSINO DO ISACK 🎰 ===\n");
            Console.WriteLine("");
            Console.WriteLine("Bem-Vindo ao Cassino do Isack");
            Console.WriteLine("Gire os slots e tente sua sorte!");
            Console.WriteLine("");
            Console.WriteLine("Aperte qualquer tecla para começar...");
            Console.WriteLine("==========================================");
            Console.ReadKey();
            Console.Clear();

        while (true)
        {
            string slot1 = emoji[random.Next(emoji.Length)];
            string slot2 = emoji[random.Next(emoji.Length)];
            string slot3 = emoji[random.Next(emoji.Length)];

            Thread.Sleep(2000); //simula delay de 2 seg

            Console.WriteLine($"|  {slot1}  |  {slot2}  |  {slot3}  |\n");

            if (slot1 == slot2 && slot2 == slot3)
            {
                Console.WriteLine("🎉 JACKPOT!!! VOCÊ VENCEU!!! 🎉");
                Console.WriteLine("");
                Console.WriteLine("Parabéns, você venceu!");
            }
            else
            {
                Console.WriteLine("😔 Não foi dessa vez, continue jogando");
            }

            Console.WriteLine("");

            Console.WriteLine("\nPressione ENTER para jogar novamente ou ESC para sair...");
            ConsoleKey key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Enter)
            {
                Console.Clear();
                Console.WriteLine("\nReiniciando o jogo...");
                Console.WriteLine("");
                Thread.Sleep(200);
                Console.Clear();
            }
            else if (key == ConsoleKey.Escape)
            {
                Console.WriteLine("\nSaindo do cassino... Até a próxima!");
                break;
            }
        }
    }
}
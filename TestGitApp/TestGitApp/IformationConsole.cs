using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestGitApp
{
    /// <summary>
    /// Класс для отображения информации о Hardware пользователя, 
    /// при использовании вызываем метод Information,
    /// так же будут введены кастомные улучшения
    /// </summary>
    internal class IformationConsole
    {
        ConsoleColor consoleColor = new ConsoleColor();
        public async void Iformation() 
        {
            consoleColor = ConsoleColor.DarkMagenta;
            Thread threadPrintWindowTitle = new Thread(Print);
            Thread threadConsole = new Thread(() =>
            {
                while (true)
                {
                    Console.WriteLine($" Поток: Консоль не умеет в несколько потоков, поэтому только синхронизация по времени помогает");
                    Thread.Sleep(1000);
                }
            });

            void Print()
            {
                ulong numder = 0;
                while (true)
                {
                    Console.Title = $" Этол окно запущено: {numder} c.";
                    Thread.Sleep(1000);
                    ++numder;
                }
            }


            static async Task<string> GetPublicIPAddressAsync()
            {
                using (var client = new HttpClient())
                {
                    string url = "https://api.ipify.org";
                    var response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                }
            }

            string publicIP = await GetPublicIPAddressAsync();


            string currentDirectory = Directory.GetCurrentDirectory();

            DriveInfo[] drives = DriveInfo.GetDrives();

            foreach (DriveInfo drive in drives)
            {
                Console.WriteLine($" Название: {drive.Name}");
                Console.WriteLine($" Тип: {drive.DriveType}");
                if (drive.IsReady)
                {
                    Console.WriteLine($" Объем диска: {drive.TotalSize}");
                    Console.WriteLine($" Свободное пространство: {drive.TotalFreeSpace}");
                    Console.WriteLine($" Метка диска: {drive.VolumeLabel}");
                    Console.WriteLine($" Nмя файловой системы: {drive.DriveFormat}");
                }
                Console.WriteLine();
            }
            Console.WriteLine($" Текущая директория: {currentDirectory}");
            Console.WriteLine($" Внешний IP-адрес: {publicIP}");

            threadPrintWindowTitle.Start();
            threadConsole.Start();

            consoleColor = ConsoleColor.Black;
        }
    }
}

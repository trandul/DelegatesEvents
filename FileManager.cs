using DelegatesEvents.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesEvents
{
    public class FileManager
    {

        public event EventHandler<FileArgs> FileFound;

        public void SearchFiles(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Папка не найдена: {directoryPath}");

            var files = Directory.EnumerateFiles(directoryPath, "*", SearchOption.AllDirectories);

            foreach (var filePath in files)
            {
                var args = new FileArgs(Path.GetFileName(filePath));

                //вызов события
                FileFound?.Invoke(this, args);

                //проверка отмены поиска
                if (args.CancelSearch)
                {
                    Console.WriteLine("Поиск отменен пользователем.");
                    return;
                }
            }
            Console.WriteLine("Поиск завершен.");
        }

    }
}

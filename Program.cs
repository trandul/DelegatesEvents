
//Тестовые данные к методу расширения
using DelegatesEvents;
using DelegatesEvents.Models;

Console.WriteLine("Тест метода расширения с делегатом");
var temperatureData = new List<Temperature>()
{
    new Temperature{ Date = DateOnly.Parse("2026-01-25"), AvgTemp = -16.3},
    new Temperature{ Date = DateOnly.Parse("2026-01-26"), AvgTemp = -20.6},
    new Temperature{ Date = DateOnly.Parse("2026-01-27"), AvgTemp = -22.4},
    new Temperature{ Date = DateOnly.Parse("2026-01-28"), AvgTemp = -8.1},
    new Temperature{ Date = DateOnly.Parse("2026-01-29"), AvgTemp = -1.7},
    new Temperature{ Date = DateOnly.Parse("2026-01-30"), AvgTemp = 2.0},
    new Temperature{ Date = DateOnly.Parse("2026-01-31"), AvgTemp = -5.3},
    new Temperature{ Date = DateOnly.Parse("2026-02-01"), AvgTemp = -14.8}
};
var maxAvgTemp = temperatureData.GetMax(x => (float)x.AvgTemp);
Console.WriteLine($"Максимальная средняя температура в промежутке {temperatureData.Min(x => x.Date).ToString("dd.MM")}.." +
    $"{temperatureData.Max(x => x.Date).ToString("dd.MM")} была {maxAvgTemp.Date.ToString("dd.MM.yy")}: {maxAvgTemp.AvgTemp}");

//события
Console.WriteLine("Тест с поиском файлов");
var manager = new FileManager();

manager.FileFound += FileFound;

try
{
    string searchDirectory = Directory.GetCurrentDirectory();
    Console.WriteLine($"Поиск файлов в директории: {searchDirectory}");
    manager.SearchFiles(searchDirectory);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при поиске файлов: {ex.Message}");
}


Console.WriteLine("Тест с отменой после 2 файлов");
var fileCount = 0;
//можно отписаться при желании
//manager.FileFound -= FileFound;
manager.FileFound += (sender, e) =>
{
    fileCount++;
    if (fileCount >= 2)
    {
        Console.WriteLine("Найдено 2 файла. Отмена поиска.");
        e.CancelSearch = true;
    }
};

try
{
    string testDir = Directory.GetCurrentDirectory();
    manager.SearchFiles(testDir);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
void FileFound(object sender, FileArgs e)
{
    Console.WriteLine($"Найден файл: {e.FileName}");
}
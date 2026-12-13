// See https://aka.ms/new-console-template for more information

using System.Security.AccessControl;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("-- Робота з файлами :) --");

//Папка і файл.
//Перевірка чи існує папка, якщо не існує, то її створимо
//Для роботи з папками ми маємо клас Directory

//string folderName = "images";
string folderName = DateTime.Now.ToString("dd.MM.yyyy HH.mm.ss");
//Якщо папка не існує
if (Directory.Exists(folderName) == false)
{
    //Створюємо папку у поточні папці
    Directory.CreateDirectory(folderName);
}
if (Directory.Exists(folderName))
{
    Console.WriteLine("Файли будемо зберігати в папці " + folderName);
}
//Буду працювати з бінарними файлами, - чисто з byte кодом
//Давай спробую зберегти фото авто з autoria
string[] urls =
{
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079706hd.webp",
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079705hd.webp",
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079698hd.webp",
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079707hd.webp",
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079714hd.webp",
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079723hd.webp",
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079724hd.webp",
    "https://cdn.riastatic.com/photosnew/auto/photo/renault_megane__667079728hd.webp"
};

//Для отриманя даних даних ми використовуємо HttpClient
using HttpClient http = new HttpClient();

foreach (var item in urls)
{
    //Отримую байти з потоку з мережі
    byte[] bytes = await http.GetByteArrayAsync(item);

    //Для роботи з файлами використовуємо File - клас
    //Як зробити унікальну назву для файлу 
    string fileName = Path.GetRandomFileName() + ".jpg"; //файл куди зберігаємо фото з мережі
                                                         //Для роботи з шляхами у файловій системі - Без різниці чи це Windows чи Linux
    string pathSave = Path.Combine(folderName, fileName); //Автомати ставити правильни / або \
                                                          //Для створення та збереження використаю класа File
    File.WriteAllBytes(pathSave, bytes);
    Console.WriteLine("Файл успішно збережено за шляхом " + pathSave);
}

//Хочу отримати інформцію про папку
//Отримати інформацію про папку
DirectoryInfo info = new DirectoryInfo(folderName);
var fullName = info.FullName;
Console.WriteLine("-- Шлях до папки " + fullName);
//розмір папки - отримую список файлів
FileInfo[] files = info.GetFiles();
//LINQ для отимання розміру файлів
long fileSizes = files.Select(x => x.Length)
    .Sum(); //Підрахує суму розмірів файлів у нашому масиві

long kbSize = (long)Math.Ceiling(fileSizes / 1024F);
Console.WriteLine("Розмір файлів у папці " + fileSizes);
Console.WriteLine("Розмір файлів в Kb " + kbSize);





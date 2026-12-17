using System.Text;

// --- Исследование 1 и 2: Внутри int и порядок байтов ---
Console.WriteLine("=== Исследования 1 и 2: int и Little-Endian ===");
Console.WriteLine($"Little-endian: {BitConverter.IsLittleEndian}");

int[] testNumbers = { 1, 256, 65536, 305419896 };
foreach (int num in testNumbers)
{
    byte[] bytes = BitConverter.GetBytes(num);
    Console.WriteLine($"Число {num} (0x{num:X8}) -> байты: {BitConverter.ToString(bytes)}");
}

// --- Исследование 3: Текст и UTF-8 (латиница vs кириллица) ---
Console.WriteLine("\n=== Исследование 3: Текст и UTF-8 ===");
string textEn = "ABC";
byte[] textBytesEn = Encoding.UTF8.GetBytes(textEn);
Console.WriteLine($"Текст: {textEn} | Символов: {textEn.Length} | Байтов UTF-8: {textBytesEn.Length} | Байты: {BitConverter.ToString(textBytesEn)}");

string textRu = "Привет";
byte[] textBytesRu = Encoding.UTF8.GetBytes(textRu);
Console.WriteLine($"Текст: {textRu} | Символов: {textRu.Length} | Байтов UTF-8: {textBytesRu.Length} | Байты: {BitConverter.ToString(textBytesRu)}");

// --- Исследование 4: Английская и русская буква 'A' / 'А' ---
Console.WriteLine("\n=== Исследование 4: Английская A и русская А ===");
string english = "A";
string russian = "А";
byte[] englishBytes = Encoding.UTF8.GetBytes(english);
byte[] russianBytes = Encoding.UTF8.GetBytes(russian);
Console.WriteLine($"Английская A: {BitConverter.ToString(englishBytes)}");
Console.WriteLine($"Русская А:    {BitConverter.ToString(russianBytes)}");

// --- Исследование 5: Обратное преобразование текста ---
Console.WriteLine("\n=== Исследование 5: Обратное преобразование строки ===");
string text3 = "Привет";
byte[] bytes3 = Encoding.UTF8.GetBytes(text3);
string restoredText = Encoding.UTF8.GetString(bytes3);
Console.WriteLine($"Исходная строка: {text3}");
Console.WriteLine($"Восстановленная: {restoredText}");

// --- Исследование 6: Обратное преобразование числа ---
Console.WriteLine("\n=== Исследование 6: Обратное преобразование числа ===");
int number2 = 123456789;
byte[] bytes2 = BitConverter.GetBytes(number2);
int restoredNumber = BitConverter.ToInt32(bytes2, 0);
Console.WriteLine($"Исходное число: {number2}");
Console.WriteLine($"Восстановленное: {restoredNumber}");
Console.WriteLine($"Байты: {BitConverter.ToString(bytes2)}");

// --- Финальный эксперимент: одни байты — разные смыслы ---
Console.WriteLine("\n=== Эксперимент: одни байты — разные смыслы ===");
byte[] data = { 0x41, 0x42, 0x43 };
Console.WriteLine($"Байты: {BitConverter.ToString(data)}");
Console.WriteLine($"Как текст UTF-8: {Encoding.UTF8.GetString(data)}");

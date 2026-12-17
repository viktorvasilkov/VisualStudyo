//Задание 1//
//литерал - это фиксированное значение, записанное прямо в исходном коде программы
//(например, число 42, строка "Привет" или логическое true (истина))
//Примеры: double a = 3.14; string Name = "Oleg"; char C = 'C'.

//Задание 2//
//char - это значимый тип, который хранит ровно один символ в кодировке UTF-16 и занимает 2 байта. Записывается в одинарных ковычках.
//string - это ссылочный тип, который хранит последовательность символов (0 и более). Записывается в двойных ковычках.

//Задание 3//
//var - это не тип, а ключевое слово, которое просит компилятор вывести тип переменной из выражения в правой части.
//После компиляции var n = 5; превращается в int n = 5; 

//var x не компилируется, потому что тип выводится из правой части, а её нет. Компилятору неоткуда узнать тип.
//var x - тип неизвестен.
//var x = 5; - тип выведен как int.
//var y = null не компилируется, потому что null не имеет собственного типа - он может быть присвоен любому ссылочному типу.
//Компилятор не может выбрать конкретный тип: string? object? List<int>? Поэтому вывести тип невозможно.
//var y = null; - ошибка в указании типа.
//string y = null; - тип указан явно.
//var y = (string)null; - тип выведен из приведения.
var n = 5; //n имеет тип int
n = "text";
n = 10; //можно - тот же тип int

//Задание 4//
//Все три метода преобразуют строку в int, но различаются способом обработки ошибок
//int.Parse выбрасывает исключение.
//Convert.ToInt32 внутренне вызывает Parse, но особым образом обрабатывает null.
//int.TryParse не выбрасывает исключений и возвращает bool.

//При вводе "abc"
//int.Parse ("abc"): выбрасывает FormatException (исключение формата). Если не перехватить исключение, программа аварийно завершиться.
//Convert.ToInt32 ("abc"): также выбрасывает FormatExteption. Поскольку внутри вызывается Parse, поведение при ошибке формата идентично.
//int.TryParse ("abc", out int result): не выбрасывает исключение, возвращает false, параметр result получает значение 0.
//Программа продолжает нормальное выполнение.

//Задание 5//
//a)да, код скомпилируется без ошибок.
string s = "A\tB\\C";
Console.WriteLine(s);
Console.WriteLine(s.Length);
//b)да, код скомпилируется без ошибок, но критически важно поставить @.
string p = @"C:\temp\new";
Console.WriteLine(p);
Console.WriteLine(p.Length);
//c)да, код скомпилируется без ошибок.
char C = 'A';
Console.WriteLine(C + 1);
Console.WriteLine((char)(C + 1));
//d)да, код скомпилируется без ошибок.
int a = 7;
int b = 2;
Console.WriteLine(a / b);
double d = a / b;
Console.WriteLine(d);
Console.WriteLine((double)a / b);

//Escape-последовательности//
Console.WriteLine("Имя:\tОлег\nПуть: \"C:\\Users\\Admin\"\n\u00A9 2026");
//Методы
static class MyMath
{
    static int Square(int x) => x * x;

    static int Max(int a, int b) => a > b ? a : b;

    static bool IsEven(int n) => n % 2 == 0;

    static void PrintLine(string text)
    {
        Console.WriteLine("-----");
        Console.WriteLine(text);
        Console.WriteLine("-----");
    }

    static void Main()
    {
        Console.WriteLine(Square(5));
        Console.WriteLine(Max(3, 9));
        Console.WriteLine(IsEven(4));
        Console.WriteLine(IsEven(7));
        PrintLine("Привет");
    }
}
//Класс
class Lamp
{
    bool IsOn = false;
    public void TurnOn() => IsOn = true;
    public void TurnOff() => IsOn = false;
    public string Status() => IsOn ? "Включена" : "Выключена";
}
class Program
{
    static void Main()
    {
        Lamp l = new Lamp();

    }
}

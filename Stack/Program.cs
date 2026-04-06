// Стек - коллекция, работающая по принципу "Последний пришел - первый ушел".
// Основные методы класса: 
// Peek() - показывает наш верхний элемент, не удаляя его.
// Pop() - удаляет наш верхний элемент.
// Push() - добавляет элемент.
// Count - это свойство, показывает количество элементов в стеке.

// Опираясь на эти данные, попробую решить следующие задачи от простых к более сложным: 
// 1. Создай стек Stack<int>. Положи в него числа 1, 2, 3. Затем достань все числа и выведи их на экран.
// 2. Создай пустой стек. Проверь, пуст ли он. Добавь один элемент. Проверь еще раз.
// 3. Создай стек. Добавь числа 1.5, 2.7, 3.9. Выведи верхний элемент (не удаляя), затем выведи количество элементов.

// По возможности со второй части буду оставлять комментарии, объясняя, что и откудавзял, от чего отталкивался и если возникли какие-то проблемы - говорить, как решал.
// Часть 2: 
// 1. Напиши метод, который переворачивает строку, используя стек.
// 2. Напиши метод, который проверяет, является ли строка палиндромом (читается одинаково слева и справа). Используй стек.
// 3. Напиши метод, который проверяет правильность расстановки только круглых скобок ().

// Часть 3:
// 1.  Проверка скобок (3 типа: (), [], {})  (дали подсказку использовать Dictionary).
// 2.  Удаление звездочек. Если в строке встречается '*', то удали верхний элемент.
// 3. Baseball Game. Если попадается "+", то сложить 2 последних числа. Если Попадается "D", то добавить удвоенное верхнее число. Если "С", то удалить верхнее число. Вывести результат.
using System.Text;

class Program
{
    static void Level1_Task1()
    {
        Stack<int> stack = new Stack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        foreach (int i in stack)
        {
            Console.WriteLine(i);
        }
    }
    static void Level1_Task2()
    {
        Stack<string> stack = new Stack<string>();

        if (stack.Count == 0)
        {
            Console.WriteLine("Стек пуст.");
        }
        stack.Push("a");
        if (stack.Count > 0)
        {
            Console.WriteLine($"Стек заполнен, количество данных: {stack.Count}");
        }
    }
    static void Level1_Task3()
    {
        Stack<double> stack = new Stack<double>();
        stack.Push(1.5);
        stack.Push(2.7);
        stack.Push(3.9);
        Console.WriteLine($"Верхний элемент: {stack.Peek()}");
        Console.WriteLine($"Количество элементов в стеке: {stack.Count}");
    }
    static string Level2_Task1(string s)
    {
        Stack<char> stack = new Stack<char>();
        StringBuilder revStr = new StringBuilder(); // Строка для хранения перевернутой строки. При использовании обычной строки - пришлось бы использовать конкатенацию, что опасно в крупных программах.
        foreach (char c in s) // Заполнение стека.
        {
            stack.Push(c);

        }
        while (stack.Count > 0) // Пока стек не пустой, добавляем и удаляем верхний элемент.
        {
            revStr.Append(stack.Pop()); // Добавляем новый элемент с каждой итерацией.
        }
        return revStr.ToString();
    }
    static bool Level2_Task2(string s)
    {
        Stack<char> stack = new Stack<char>();
        s = s.ToLower().Replace(" ", ""); // Преобразуем в нижний регистр и убираем пробелы, в случае, если у нас не 1 слово, а предложение.
        StringBuilder str = new StringBuilder();
        foreach (char c in s)
        {
            stack.Push(c);
        }
        while (stack.Count > 0)
        {
            str.Append(stack.Pop());
        }
        if (s == str.ToString())
        {
            Console.WriteLine("Палиндром");
            return true;
        }
        else
        {
            Console.WriteLine("Не палиндром");
            return false;
        }
    }
    static bool Level2_Task3(string s)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in s)
        {
            if (c == '(')
            {
                stack.Push(c);
            }
            else if (c == ')')
            {
                if (stack.Count == 0)
                {
                    return false;
                }
                stack.Pop();
            }
        }
        return stack.Count == 0;
    }
    static bool Level3_Task1(string s)
    {
        Stack<char> stack = new Stack<char>();
        Dictionary<char, char> dict = new Dictionary<char, char>()
        {
            {')', '(' }, // в качестве ключа используем закрывающую скобку, чтобы при встрече знать, какая скобка у нее в паре.
            {']', '[' },
            {'}', '{' }
        };
        foreach (char c in s)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (stack.Count == 0)
                {
                    return false;
                }
                char top = stack.Pop();
                if (top != dict[c])
                {
                    return false;
                }
            }
        }
        return stack.Count == 0;
    }
    static string Level3_Task2(string s)
    {
        Stack<char> stack = new Stack<char>();
        foreach (char c in s)
        {
            if (stack.Count > 0 && c == '*')
            {
                stack.Pop();
            }
            else
            {
                stack.Push(c);
            }
        }
        char[] arr = new char[stack.Count];
        for (int i = stack.Count - 1; i >= 0; i--)
        {
            arr[i] = stack.Pop();
        }
        return new string(arr);
    }
    static int Level3_Task3(string[] s)
    {
        Stack<int> stack = new Stack<int>();
        foreach (string c in s)
        {
            if (stack.Count > 0 && c == "D")
            {
                int numberX2;
                numberX2 = stack.Peek() * 2;
                stack.Push(numberX2);
            }
            else if (stack.Count > 0 && c == "C")
            {
                stack.Pop();
            }
            else if (stack.Count >= 2 && c == "+")
            {
                int lastNum = stack.Pop();
                int lastSecond = stack.Peek();
                stack.Push(lastNum);
                stack.Push(lastSecond + lastNum);
            }
            else
            {
                stack.Push(int.Parse(c));
            }
        }
        int total = 0;
        while (stack.Count > 0)
        {
            total += stack.Pop();
        }
        return total;
    }
        static void Main()
        {
            // Задача 1: 
            Level1_Task1();

            // Задача 2:
            Level1_Task2();

            // Задача 3: 
            Level1_Task3();


            // 2 часть:

            // Задача 1:
            Console.WriteLine(Level2_Task1("hello"));

            // Задача 2:
            Console.WriteLine(Level2_Task2("hello"));

            // Задача 3:
            // Воспользовался шаблоном для решения, сам сделал немного неправильно, указав не то условие(else if проверяло сразу все и Count > 0).
            Console.WriteLine(Level2_Task3("()()()()"));

            // 3 часть: 

            // Задача 1: 
            // Решил сам, но опираясь на прошлую задачку, усложнена только словарем, по этому буду считать, что решил сам не полностью(ведь дали подсказку на счет использования словаря, а так-же прошлую задачу я использовал шаблон).
            Console.WriteLine(Level3_Task1("{[]}"));

            // Задача 2: 
            Console.WriteLine(Level3_Task2("leet**cod*e"));

            // Задача 3: 
            Console.WriteLine(Level3_Task3(new string[] { "5", "2", "C", "D", "+" }));
        }
    }

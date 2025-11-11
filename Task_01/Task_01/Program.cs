using System.Globalization;

namespace Task_01
{
    internal class Program
    {
        static void Swap<T>(List<T> list, int index1, int index2)
        {
            T temp = list[index1];
            list[index1] = list[index2];
            list[index2] = temp;
        }
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine()!);
            switch (n)
            {
                case 1:
                    string input = Console.ReadLine()!;
                    if (int.TryParse(input, out int value))
                    {
                        var t = new Type<int>(value);
                        Console.WriteLine(t.ToString());
                    }
                    else
                    {
                        var t = new Type<string>(input);
                        Console.WriteLine(t.ToString());
                    }
                    break;
                case 2:
                    int p = int.Parse(Console.ReadLine()!);
                    List<Type<string>> t2 = new List<Type<string>>();
                    for(int i = 0; i< p; i++)
                    {
                        string input2 = Console.ReadLine()!;
                        var t = new Type<string>(input2);
                        t2.Add(t);
                    }
                    foreach (var def in t2)
                        Console.WriteLine(def.ToString());
                    break;
                case 3:
                    int p3 = int.Parse(Console.ReadLine()!);
                    List<Type<int>> t3 = new List<Type<int>>();
                    for (int i = 0; i < p3; i++)
                    {
                        int input2 = int.Parse(Console.ReadLine()!);
                        var t = new Type<int>(input2);
                        t3.Add(t);
                    }
                    foreach (var def in t3)
                        Console.WriteLine(def.ToString());
                    break;
                case 4:
                    int p4 = int.Parse(Console.ReadLine()!);
                    List<Type<string>> t4 = new List<Type<string>>();
                    for (int i = 0; i < p4; i++)
                    {
                        string input2 = Console.ReadLine()!;
                        var t = new Type<string>(input2);
                        t4.Add(t);
                    }
                    string indexes = Console.ReadLine()!;
                    string[] arr = indexes.Split();
                    Swap(t4,int.Parse(arr[0]), int.Parse(arr[1]));
                    foreach (var def in t4)
                        Console.WriteLine(def.ToString());
                    break;
                case 5:
                    int p5 = int.Parse(Console.ReadLine()!);
                    List<Type<int>> t5 = new List<Type<int>>();
                    for (int i = 0; i < p5; i++)
                    {
                        int input2 = int.Parse(Console.ReadLine()!);
                        var t = new Type<int>(input2);
                        t5.Add(t);
                    }
                    string indexes5 = Console.ReadLine()!;
                    string[] arr5 = indexes5.Split();
                    Swap(t5, int.Parse(arr5[0]), int.Parse(arr5[1]));
                    foreach (var def in t5)
                        Console.WriteLine(def.ToString());
                    break;
                case 7:
                    int p6 = int.Parse(Console.ReadLine()!);
                    List<Type<double>> boxes = new List<Type<double>>();

                    for (int i = 0; i < p6; i++)
                    {
                        double value6 = double.Parse(Console.ReadLine()!);
                        boxes.Add(new Type<double>(value6));
                    }

                    double compareValue = double.Parse(Console.ReadLine()!);
                    Type<double> element = new Type<double>(compareValue);

                    int result = Type<double>.CountGreaterThan(boxes, element);
                    Console.WriteLine(result);
                    break;
                case 6:
                    int p7 = int.Parse(Console.ReadLine()!);
                    List<Type<string>> stringBoxes = new List<Type<string>>();

                    for (int i = 0; i < p7; i++)
                    {
                        string input7 = Console.ReadLine()!;
                        stringBoxes.Add(new Type<string>(input7));
                    }

                    string compareString = Console.ReadLine()!;
                    Type<string> elementStr = new Type<string>(compareString);

                    int resultStr = Type<string>.CountGreaterThan(stringBoxes, elementStr);
                    Console.WriteLine(resultStr);
                    break;
                case 8:
                    CustomList<string> list = new CustomList<string>();

                    while (true)
                    {
                        string input8 = Console.ReadLine()!;
                        if (input8 == "END") break;

                        string[] parts = input8.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string command = parts[0];

                        switch (command)
                        {
                            case "Add":
                                list.Add(parts[1]);
                                break;

                            case "Remove":
                                int index = int.Parse(parts[1]);
                                list.Remove(index);
                                break;

                            case "Contains":
                                Console.WriteLine(list.Contains(parts[1]));
                                break;

                            case "Swap":
                                int index1 = int.Parse(parts[1]);
                                int index2 = int.Parse(parts[2]);
                                list.Swap(index1, index2);
                                break;

                            case "Greater":
                                Console.WriteLine(list.CountGreaterThan(parts[1]));
                                break;

                            case "Max":
                                Console.WriteLine(list.Max());
                                break;

                            case "Min":
                                Console.WriteLine(list.Min());
                                break;

                            case "Print":
                                list.Print();
                                break;
                        }
                    }
                    break;
                case 9:
                    CustomList<string> list9 = new CustomList<string>();

                    while (true)
                    {
                        string input9 = Console.ReadLine()!;
                        if (input9 == "END") break;

                        string[] parts = input9.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string command = parts[0];

                        switch (command)
                        {
                            case "Add":
                                list9.Add(parts[1]);
                                break;

                            case "Remove":
                                int index = int.Parse(parts[1]);
                                list9.Remove(index);
                                break;

                            case "Contains":
                                Console.WriteLine(list9.Contains(parts[1]));
                                break;

                            case "Swap":
                                int index1 = int.Parse(parts[1]);
                                int index2 = int.Parse(parts[2]);
                                list9.Swap(index1, index2);
                                break;

                            case "Greater":
                                Console.WriteLine(list9.CountGreaterThan(parts[1]));
                                break;

                            case "Max":
                                Console.WriteLine(list9.Max());
                                break;

                            case "Min":
                                Console.WriteLine(list9.Min());
                                break;

                            case "Print":
                                list9.Print();
                                break;

                            case "Sort":
                                Sorter.Sort(list9);
                                break;
                        }
                    }
                    break;
                case 10:
                    CustomList<string> list10 = new CustomList<string>();

                    while (true)
                    {
                        string input10 = Console.ReadLine()!;
                        if (input10 == "END") break;

                        string[] parts = input10.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string command = parts[0];

                        switch (command)
                        {
                            case "Add":
                                list10.Add(parts[1]);
                                break;

                            case "Remove":
                                int index = int.Parse(parts[1]);
                                list10.Remove(index);
                                break;

                            case "Contains":
                                Console.WriteLine(list10.Contains(parts[1]));
                                break;

                            case "Swap":
                                int index1 = int.Parse(parts[1]);
                                int index2 = int.Parse(parts[2]);
                                list10.Swap(index1, index2);
                                break;

                            case "Greater":
                                Console.WriteLine(list10.CountGreaterThan(parts[1]));
                                break;

                            case "Max":
                                Console.WriteLine(list10.Max());
                                break;

                            case "Min":
                                Console.WriteLine(list10.Min());
                                break;

                            case "Print":
                                
                                foreach (var element10 in list10)
                                {
                                    Console.WriteLine(element10);
                                }
                                break;

                            case "Sort":
                                Sorter.Sort(list10);
                                break;
                        }
                    }
                    break;
            }  
        }
    }
}

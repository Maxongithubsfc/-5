using System;
using System.ComponentModel.Design;
using System.Data;
using System.Xml.Serialization;
class Program
{
    static void Main()
    {
        int choice;
        do
        {
            Console.WriteLine("1.Виконати блок 1\n2.Виконати блок 2\n0.Вихід");
            choice = int.Parse(Console.ReadLine());
            switch(choice)
            {
                case 1:
                    DoBlock_1();
                    break;
                case 2:
                    DoBlock_2();
                    break;
                default:
                    Console.WriteLine("Спробуйте ще раз");
                    break;     
            }
        }
        while(choice!=0);
    }
    static void DoBlock_1()
    {
        int[] array = TheWayToFillArray();
        Console.WriteLine(Sum(array,FindMinElementIndex(array),FindMaxElementIndex(array)));
        int[] TheWayToFillArray()
        {
            int choice;
            while(true)
            {
                Console.WriteLine("1.Заповнити масив автоматично\n2.Заповнити масив вручну\nДля виходу введіть 0");
                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        return AutoFillArray();
                    case 2:
                        while(true)
                        {
                            Console.WriteLine("1.В різних рядках\n2.В одному рядку ");
                            int choice_second = int.Parse(Console.ReadLine());
                            switch(choice_second)
                            {
                                case 1:
                                    return FillArrayManuallyInDifferentLines();
                                case 2:
                                    return FillArrayManuallyInOneLine();
                                default:
                                    break;
                            }
                        }
                    default:
                        break;
                }
            }   
        }
    }
    static void DoBlock_2()
    {
        int [] sortedPricesOfProducts = SortOFPrices(FillingOfPrices());
        Console.WriteLine(TotalPrice(sortedPricesOfProducts));
    }
    static int[] FillingOfPrices()
    {
        int[] pricesOfProducts;
        Console.WriteLine("Вводьте ціни на товари через пробіл");
        string input = Console.ReadLine();
        string[] inputToArray = input.Split(' ');
        pricesOfProducts = new int[inputToArray.Length];
        for(int i = 0; i<inputToArray.Length;i++)
        {
            pricesOfProducts[i] = Convert.ToInt32(inputToArray[i]);
        }
        return pricesOfProducts;
    }
    static int[] SortOFPrices(int[] unsortedPrices)
    {
        bool changes;
        do
        {
            changes = false;
            for(int i = 0;i < unsortedPrices.Length - 1;i++)
            {
                if(unsortedPrices[i] < unsortedPrices[i+1])
                {
                    int temp = unsortedPrices[i];
                    unsortedPrices[i] = unsortedPrices[i+1];
                    unsortedPrices[i+1] = temp;
                    changes = true;
                }
            }
        } 
        while(changes == true);
        return unsortedPrices;
    }
    static int TotalPrice(int [] PricesOfProducts)
    {
        int price = 0;
        for(int i = 0;i<PricesOfProducts.Length;i++)
        {
            if((i+1)%5 != 0)
            {
                price+=PricesOfProducts[i];
            }
        }
        return price;
    }
    static int[] AutoFillArray()
    {
        int[] array;
        Console.Clear();
        Console.WriteLine("Введіть кількість елементів масиву");
        int numberOfElements = Convert.ToInt32(Console.ReadLine());
        array = new int[numberOfElements];
        var randomizer = new Random();
        for (int i = 0; i < numberOfElements; i++)
        {
            array[i] = randomizer.Next();
        }
        Console.Write("Елементи масиву: ");
        foreach (int item in array)
        {
            Console.Write(item + " ");
        }
        return array;
    }
    static int[] FillArrayManuallyInDifferentLines()
    {
        int[] array;
        Console.Clear();
        Console.WriteLine("Введіть кількість елементів масиву");
        int numberOfElements = Convert.ToInt32(Console.ReadLine());
        array = new int[numberOfElements];
        Console.WriteLine("Вводьте елементи по черзі");
        for (int i = 0;i < numberOfElements; i++)
        {
            array[i] = Convert.ToInt32(Console.ReadLine());
        }
        return array;
    }
    static int[] FillArrayManuallyInOneLine()
    {
        int[] array;
        string[] arrayString;
        Console.Clear();
        Console.WriteLine("Вводьте елементи через пробіл");
        string input = Console.ReadLine();
        arrayString = input.Split(' ');
        array = new int[arrayString.Length];
        for(int i = 0;i < arrayString.Length;i++)
        {
            array[i] = int.Parse(arrayString[i]);
        }
        return array;
    }
    
    static int FindMinElementIndex(int[] array)
    {   
        int index = -1;
        int min = int.MaxValue;
        for(int i = 0;i < array.Length;i++)
        {
            if(array[i] < min)
            {
                    min = array[i];
                    index = i;
            }
        }
        return index;
    }
    static int FindMaxElementIndex(int[] array)
    {
        int index = -1;
        int max = int.MinValue;
        for(int i = 0;i < array.Length;i++)
        {
            if(array[i]> max)
            {
            max = array[i];
            index = i;     
            }  
        }
        return index;
    }
    static int Sum(int[] array,int minElemIndex,int maxElemIndex)
    {
        int sum = 0;
        for(int i = minElemIndex+1;i<maxElemIndex;i++)
        {
            sum += array[i];
        }
        return sum;
    }
}
namespace array;

internal class Program
{
    static void Main(string[] args)
    {


        int[] resizedArray = Array.ResizedArray([1, 2, 3, 4, 5], 3);
        Console.WriteLine("Resized Array: ");
        for (int i = 0; i < resizedArray.Length; i++)
        {
            Console.WriteLine(resizedArray[i]);
        }

        Helper helper = new Helper();
        int[] array = { 1, 2, 3, 4, 5 };
        helper.AddElement(ref array, 6);
       /* Console.WriteLine(" New Array : ");
        for (int i = 0; i < array.Length; i++)
        {
            Console.WriteLine(array[i]);*/


            helper.DeleteElement(ref array, 0);
            Console.WriteLine(" New Array : ");
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }

        }
    }
    // Task1. 
    class Array
    {

        public static int[] ResizedArray(int[] originalArray, int newSize)
        {
            int[] resizedArray = new int[newSize];
            int elementsToCopy;
            if (newSize > originalArray.Length)
            {
                elementsToCopy = originalArray.Length;
            }
            else
            {
                elementsToCopy = newSize;
            }
            for (int i = 0; i < elementsToCopy; i++)
            {
                resizedArray[i] = originalArray[i];
            }
            return resizedArray;
        }
    }







    //Task2. Arraya ADD ve Delete methodu elave et. ADD methodu arraya yeni element elave etsin, Delete methodu ise gonderilen indexdeki elementi silsin.

    class Helper
    {
        public void AddElement(ref int[] array, int newElement)
        {
            int[] newArray = new int[array.Length + 1];
            for (int i = 0; i < array.Length; i++)
            {
                newArray[i] = array[i];
            }
            newArray[array.Length] = newElement;
            array = newArray;
        }


        public void DeleteElement(ref int[] array, int index)
        {
            if (index < 0 || index >= array.Length)
            {
                Console.WriteLine("Index out of range");
                return;
            }
            int[] newArray = new int[array.Length - 1];
            for (int i = 0, j = 0; i < array.Length; i++)
            {
                if (i != index)
                {
                    newArray[j++] = array[i];
                }

            }
            array = newArray;
        }
    }

    


namespace davaleba_1
{
    internal class ArrayHelper
    {
        public static void PrintArray<T>(T[] array)
        {
            for (int i = array.Length - 1; i >= 0; i--)
            {
                Console.Write(array[i]);
            }
        }

        public static T GetFirstElement<T>(T[] arry){
            return arry[0];
        }

        public static T GetLastElement<T>(T[] arry)
        {
            return arry[arry.Length -1];
        }

        public static bool ContainsElement<T>(T[] arry,T element)
        {
            for (int i = 0; i<arry.Length; i++)
            {
                if (arry[i].Equals(element))
                {
                    return true;
                }
            }
            return false;
        }

        public static int CountElements<T>(T[] collections)
        {
            int count = 0;
            foreach (var item in collections)
            {
                count++;
            }


            return count;
        }


        public static int FindIndex<T>(T[] collections, T element)
        {
            for (int i = 0; i < collections.Length; i++)
            {
                if (collections[i].Equals(element))
                {
                    return i;
                }
            }

            return -1;
        }



        public static T[] Swap<T>(T[] collections, int ind1, int ind2)
        {

            T temp = collections[ind1];  
            collections[ind1] = collections[ind2];
            collections[ind2] = temp;


            return collections;

        }

    }
}

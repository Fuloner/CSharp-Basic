namespace Lesson14_习题
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            int[] arr = new int[20];
            Random r = new Random();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = r.Next(0,101);
            }

            int index = 0;
            int temp = 0;

            for (int n = 0; n <arr.Length; n++)
            {
                for (int i = 0; i < arr.Length - n; i++)
                {
                    if (arr[i]< arr[index])
                    {
                        index = i;
                    }
                }

                if(index != arr.Length - 1 - n)
                {
                    temp = arr[index];
                    arr[index] = arr[arr.Length - 1 - n];
                    arr[arr.Length - 1 - n] = temp;
                }
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
        }
    }
}

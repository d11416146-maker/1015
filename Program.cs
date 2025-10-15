namespace _1015
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // 1.看函式 2.看回傳值 int 3.輸入參數int x, int y, int z
            int FindClosest(int x, int y, int z)
            {
                //1.輸入
                int dX = x - z;
                int dY = y - z;
                //2.處理
                if (dX < 0) dX = -dX;
                if (dY < 0) dY = -dY;

                //3.輸出
                if (dX < dY)
                {
                    return 1;
                }
                else if (dX > dY)
                {
                    return 2;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}

namespace _2651
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //分析函式 1.回傳值int 2.帶入參數int num1, int num2
            int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
        {
            //1.輸入
            //int arrivalTime, int delayedTime

            //2.處理
            int comput;
            comput = arrivalTime + delayedTime;
            comput = comput % 24;

            //3.輸出
            int result;
            result = comput;
            return result;
        }

    }
    }
}

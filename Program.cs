using System;

class LoopOptimization
{
    public void ShowNumbers()
    {
        for (int i = 1; i <= 100; i++)
        {
            if (i == 77)
                break; // หยุดทันทีเมื่อเจอ 77

            if (i % 3 == 0)
                continue; // ข้ามเลขที่หารด้วย 3 ลงตัว

            Console.WriteLine(i);
        }
    }
}

class Program
{
    static void Main()
    {
        LoopOptimization loop = new LoopOptimization();
        loop.ShowNumbers();
    }
}


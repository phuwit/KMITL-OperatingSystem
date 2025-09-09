using System;
using System.Threading;

namespace OS_Problem_02
{
    class Thread_safe_buffer
    {
        static readonly int[] TSBuffer = new int[10];
        static int Front = 0;
        static int Back = 0;
        static int Count = 0;

        static void Enqueue(int eq)
        {
            TSBuffer[Back] = eq;
            Back++;
            Back %= 10;
            Count += 1;
        }

        static int Dequeue()
        {
            int x = 0;
            x = TSBuffer[Front];
            Front++;
            Front %= 10;
            Count -= 1;
            return x;
        }

        static void Enqueue1to50(object threadNo)
        {
            int i;

            for (i = 1; i < 51; i++)
            {
                Enqueue(i);
                Thread.Sleep(5); //ห้ามแก้ไขหรือเปลี่ยนแปลงบรรทัดนี้/Editing or Modification of this line is forbidden
            }
        }

        static void Enqueue100to150(object threadNo)
        {
            int i;

            for (i = 100; i < 151; i++)
            {
                Enqueue(i);
                Thread.Sleep(7); //ห้ามแก้ไขหรือเปลี่ยนแปลงบรรทัดนี้/Editing or Modification of this line is forbidden
            }
        }


        static void DequeueAndLog(object threadNo)
        {
            int i;
            int j;

            for (i=0; i< 60; i++)
            {
                j = Dequeue();
                Console.WriteLine("j={0}, thread:{1}", j, threadNo);
                Thread.Sleep(16); //ห้ามแก้ไขหรือเปลี่ยนแปลงบรรทัดนี้/Editing or Modification of this line is forbidden
            }
        }
        static void Main(string[] args)
        {
            Thread t1to50 = new Thread(() => Enqueue1to50());
            Thread t100to150 = new Thread(() => Enqueue100to150());
            Thread dequeue1 = new Thread(() => DequeueAndLog());
            Thread dequeue2 = new Thread(() => DequeueAndLog());
            Thread dequeue3 = new Thread(() => DequeueAndLog());

            t1to50.Start(100);
            t100to150.Start(200);
            dequeue1.Start(1);
            dequeue2.Start(2);
            dequeue3.Start(3);
        }
    }
}

class Program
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
        Thread enqueue1to50 = new Thread(() => Enqueue1to50(100));
        Thread enqueue100to150 = new Thread(() => Enqueue100to150(200));
        Thread dequeue1 = new Thread(() => DequeueAndLog(1));
        Thread dequeue2 = new Thread(() => DequeueAndLog(2));
        Thread dequeue3 = new Thread(() => DequeueAndLog(3));

        enqueue1to50.Start();
        enqueue100to150.Start();
        dequeue1.Start();
        dequeue2.Start();
        dequeue3.Start();
    }
}

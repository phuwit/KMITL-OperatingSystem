class Program
{
    const int QUEUE_SIZE = 10;
    static readonly int[] queue = new int[QUEUE_SIZE];
    static int Front = 0;
    static int Back = 0;
    static int Count = 0;

    static void Enqueue(int eq)
    {
        queue[Back] = eq;
        Back++;
        Back %= 10;
        Count += 1;
    }

    static int Dequeue()
    {
        int x = 0;
        x = queue[Front];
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

        for (i = 0; i < 60; i++)
        {
            j = Dequeue();
            Console.WriteLine("Dequeued {0} @Thread {1}", j, threadNo);
            Thread.Sleep(16); //ห้ามแก้ไขหรือเปลี่ยนแปลงบรรทัดนี้/Editing or Modification of this line is forbidden
        }
    }
    static void Main(string[] args)
    {
        Thread enqueue1to50 = new(() => Enqueue1to50(100));
        Thread enqueue100to150 = new(() => Enqueue100to150(200));
        Thread dequeue1 = new(() => DequeueAndLog(1));
        Thread dequeue2 = new(() => DequeueAndLog(2));
        Thread dequeue3 = new(() => DequeueAndLog(3));

        enqueue1to50.Start();
        enqueue100to150.Start();
        dequeue1.Start();
        dequeue2.Start();
        dequeue3.Start();
    }
}

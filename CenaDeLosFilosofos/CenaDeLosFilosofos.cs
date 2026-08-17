 using System;
 using System.Threading;

 namespace CenaDeLosFilosofos;

 class Fork
 {
     public int id { get; }
     private readonly object _lock = new object();
     
     public Fork(int id) => this.id = id;
     public void PickUp() => Monitor.Enter(_lock);
     public void PutDown() => Monitor.Exit(_lock);
 }
 
 class Philosopher
 {
   private readonly int id;
   private readonly Fork left;
   private readonly Fork right;
   private readonly Random random = new Random();
   
   public Philosopher(int id, Fork left, Fork right)
   {
      this.id = id;
      this.left = left;
      this.right = right;
   }

   private void TakeFork(Fork fork)
   {
       fork.PickUp();
       Console.WriteLine($"Filosofo {id} tomo tenedor {fork.id}");
   }
   public void Dine()
   {
       while (true)
       {
           Console.WriteLine($"Filosofo {id} pensando");
           Thread.Sleep(random.Next(100,500));

           if (id % 2 == 0)
           {
               TakeFork(left);
               TakeFork(right);
           }
           else
           {
               TakeFork(right);
               TakeFork(left);
           }
           
           Console.WriteLine($"Filosofo {id} comiendo con {left.id} y {right.id}");
           Thread.Sleep(random.Next(100,500));

           left.PutDown();
           right.PutDown();
           Console.WriteLine($"Filosofo {id} solto tenedores {left.id} y {right.id}");
           
       }
   }
 }

 class Application
 {
     private const int N = 5;
     
     static void Main()
     {
         var forks = new Fork[N];
         for (int i = 0; i < N; i++)
             forks[i] = new Fork(i);
         
         var threads = new Thread[N];
         for (int i = 0; i < N; i++)
         {
             var philosopher = new Philosopher(i, forks[i], forks[(i + 1) % N]);
             threads[i] = new Thread(philosopher.Dine);
         }
         
         foreach(var thread in threads)
             thread.Start();
         foreach (var thread in threads)
             thread.Join();
     }
 }
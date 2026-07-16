// This program will demonstrate creating my own queue
// Austen Hernandez
// 7.15.26

using Build_Queue.SimpleQueue;

public class Program
{
    public static void Main()
    {
        SimpleQueue queue = new SimpleQueue();
        queue.Enqueue("Knight");
        queue.Enqueue("Mage");
        queue.Enqueue("Archer");
        queue.Enqueue("Druid");
        queue.Enqueue("Barbarian");
        queue.Enqueue("Wizard");
        queue.Enqueue("Goblin");
        queue.Enqueue("Rogue");
        queue.Enqueue("Ranger");
        queue.Enqueue("JOE");
        queue.Enqueue("Fighter");

        Console.WriteLine(queue.Peek());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        if (queue.IsEmpty())
        {
            Console.WriteLine("Empty \n");
        }
        else
            Console.WriteLine("Not Empty \n");
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        if (queue.IsEmpty())
        {
            Console.WriteLine("Empty \n");
        }
        else
            Console.WriteLine("Not Empty \n");
    }
    
}
using System;
using System.Collections.Generic;
using System.Text;

namespace Build_Queue.SimpleQueue
{
    public class SimpleQueue
    {
        private string[] items = new string[10];
        private int count = 0;
        public void Enqueue(string item)
        {
            if (count == 10)
            {
                Console.WriteLine("Queue is full \n");
            }
            else
            {
                Console.WriteLine($"Adding {item} to the queue...");
                items[count] = item;
                count++;
            }
        }
        public string Dequeue()
        {
            string removedItem = items[0];
            for(int i = 0; i < items.Count(); i++)
            {
                if (items.Count()-1 == i)
                {
                    items[i] = null;
                }
                else
                    items[i] = items[i + 1];
            }
            count--;
            return removedItem;
        }
        public string Peek()
        {
            return items[0];
        }
        public bool IsEmpty()
        {
            if(count == 0)
            {
                return true;
            }
            else { return false; }
        }
        public void DisplayQueue()
        {
            for(int i = 0;i < items.Length;i++)
            {
                Console.WriteLine(items[i]);
            }
        }
    }
}

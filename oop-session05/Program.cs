namespace oop_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            /*Q1 Object Copying
             * 
             * a) What happens when you assign one object variable to another object variable? 
             * 
             * Objects are reference types, so the assignment copies only the reference not the object itself.
             * Both variables then point to the same object on the heap.
             * Any change made through one variable is visible through the other.
             * 
             * 
             * b) Does assigning one object to another create a new object? Explain.
             * 
             * no , Objects are reference types, so the assignment copies only the reference not the object itself.
             * so both point to the same object in the heap
             * 
             * c) What is the difference between copying an object and copying its reference ?
             * 
             * copying an object like shallow copy and deep copy creates a new object on the heap with the same data
             * copying the reference copies only the address so both variables point to the same object on heap.
             * 
             */
            #endregion
        }
    }
}

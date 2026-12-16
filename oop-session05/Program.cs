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

            #region Question02
            /*
             * 
             * Q2 Shallow Copy vs Deep Copy
             * 
             * a) What is a Shallow Copy?
             * 
             * Shallow copy is a one of object copying types that creates a new object and copies all value type fields
             * Shallow copy don't copy the nested objects so both objects point to the same nested objects
             * 
             * b) What is a Deep Copy?
             * 
             * Deep Copy is a one of object copying types that creates a new object and copies all value type fields and Nested objects
             * 
             * c) What happens to reference-type members when a Shallow Copy is created?
             * 
             * only the references of reference-type members are copied, not the objects they point to. 
             * Both the original object and the copy refer to the same objects in memory.
             * it will copy the reference and objects will point to the same 
             * 
             * d) What happens to reference-type members when a Deep Copy is created?
             * 
             * The copying is done recursively, so nested objects are copied too.
             * The original and the copy refer to separate objects in memory.
             * 
             * e) Give one situation where Deep Copy would be safer than Shallow Copy.
             * 
             * when you need to modify a copy of an object without affecting the original, 
             * and the object contains reference-type members.
             * 
            */
            #endregion
        }
    }
}

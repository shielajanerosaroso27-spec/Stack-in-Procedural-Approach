using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_in_Procedural_Approach
{
    internal class Program
    {
        //Rosaroso, Shiela Jane B.
        //IT402P

        // Global stack variables (Procedural approach)
        // stack array stores the elements
        // top keeps track of the top position of the stack
        static int[] stack = new int[5];
        static int top = -1;

        static void Main(string[] args)
        {
            int choice = 0;

            
            // Loop runs until the user chooses to exit
            do
                
            {
                Console.Clear();

                Console.WriteLine("\n----- STACK MENU -----");
                Console.WriteLine("1. Push");
                Console.WriteLine("2. Pop");
                Console.WriteLine("3. Display");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");
              

                try
                {
                    

                    // Read user choice
                    choice = Convert.ToInt32(Console.ReadLine());

                    // Perform operation based on user choice
                    switch (choice)
                    {
                        case 1:
                            Push(); // Add element to stack
                            break;

                        case 2:
                            Pop();// Remove top element from stack
                            break;

                        case 3:
                            Display();// Show all elements in stack
                            break;

                        case 4:
                            Console.WriteLine("Exiting program...");
                            
                            break;

                        default:
                            // Handles non-numeric input
                            Console.WriteLine("Invalid choice! Try again.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    

                }
                catch (Exception ex)
                {
                    // Handles any other unexpected errors
                    Console.WriteLine("Error: " + ex.Message);
                }

            } while (choice != 5);
        }

        // Push method: adds an element to the stack
        static void Push()
        {
            try
            {
                // Check for stack overflow
                if (top == stack.Length - 1)
                {
                    Console.WriteLine("Stack Overflow! Stack is full.");
                    

                    return;
                }

                Console.Write("Enter value to push: ");

                int value = Convert.ToInt32(Console.ReadLine());

                top++;
                stack[top] = value;

                Console.WriteLine("Element pushed successfully.");
                


            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter an integer.");
               
            }
        }

        // Pop method: removes the top element from the stack
        static void Pop()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack Underflow! Stack is empty.");
                
                return;
            }

            Console.WriteLine("Popped element: " + stack[top]);
      
            top--;
        }
        // Display method: shows all elements of the stack
        static void Display()
        {
            // Check if stack is empty
            if (top == -1)
            {
                Console.WriteLine("Stack is empty.");
               
                return;
            }

            Console.WriteLine("Stack elements (Top to Bottom):");
            
            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine(stack[i]);
            }
            Console.ReadKey();
        }
    }
}




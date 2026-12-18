namespace Session04_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Q1 

            // a) What is Abstraction in Object-Oriented Programming?

            // Answer:
            // Abstraction is the process of hiding unnecessary implementation details and
            // exposing only the essential features of an object.


            // b) Why is abstraction considered one of the four pillars of OOP?

            // Answer:
            // Because it reduces complexity by focusing on what an object does rather than how it does it.
            // It also makes the code easier to use,maintain, and extend.

            #endregion

            #region Part01 Q2 

            // a) What is the difference between an Abstract Class and an Interface?

            // Answer:
            // abstract class can contain fields, constructors, abstract members, and implemented members.
            // interface defines a contract that implementing classes must follow.
            // interface cannot contain instance field or instance constructors.


            // b) When would you choose an Interface instead of an Abstract Class?

            // Answer:
            // I would choose an interface when different classes need to share a common behavior
            // without sharing the same base class.


            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

            // Answer:
            // No, a class in C# can inherit from only one base class.
            // Yes, a class can implement multiple interfaces.

            #endregion


        }
    }
}

namespace Session03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 - Q1

            // Q1 (a): Method Overloading vs Method Overriding

            // Method Overloading:
            // Defining multiple methods with the same name but different parameter lists.
            // It is resolved at compile time.

            // Method Overriding:
            // Redefining an inherited virtual or abstract methodin a derived class using the override keyword,
            // while keeping the same method signature.
            // It is resolved at runtime.


            // Q1 (b): Static Binding vs Dynamic Binding

            // Static Binding (Early Binding):
            // The method to be called is determined at compile time based on the declared types and method signatures.

            // Dynamic Binding (Late Binding):
            // The overridden method to be executed is determined at runtime based on the actual type of the object.

            #endregion

            #region Part01 - Q2

            // (a): What is the purpose of the sealed keyword when applied to a class?

            // It prevents other classes from inheriting from that class.


            // (b): What is the difference between a sealed class and a sealed method?

            // sealed class prevents inheritance from the class.
            // sealed method prevents further overriding of an overridden method in derived classes.


            // (c): Can a sealed method be overridden? Why?

            // No, because the sealed keyword prevents further overriding of the method in derived classes.

            #endregion

            
        }
    }
}

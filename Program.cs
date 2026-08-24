namespace OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Object Copying
            #region a) What happens when you assign one object variable to another object variable?
            // When you assign one object variable to another, both variables refer to the same object in memory. Changes made through one variable will affect the other since they point to the same instance.
            #endregion
            #region b) Does assigning one object to another create a new object? Explain.
            // No, assigning one object to another does not create a new object. It simply copies the reference to the existing object, meaning both variables point to the same memory location.
            #endregion
            #region c) What is the difference between copying an object and copying its reference?
            // Copying an object creates a new instance of the object with the same values, while copying its reference means both variables point to the same instance in memory. Changes to one will affect the other in the case of reference copying, but not in object copying.
            #endregion
            #endregion

            #region Q2 ) Shallow Copy vs Deep Copy
            #region a) What is a Shallow Copy?
            // A shallow copy creates a new object, but it copies the references of the original object's reference-type members. This means that the new object and the original object share the same instances of any reference-type members, so changes to those members will affect both objects.
            //A shallow copy creates a new main object, but its reference-type members still point to the same referenced objects as the original.

            #endregion
            #region b) What is a Deep Copy?
            //A deep copy creates a new main object and also creates new instances of all reference-type members, ensuring that the new object is completely independent of the original.
            #endregion
            #region c) What happens to reference-type members when a Shallow Copy is created?
            // When a shallow copy is created, the reference-type members of the new object point to the same instances as those in the original object. Therefore, changes made to these reference-type members in either object will affect both objects.
            #endregion
            #region d) What happens to reference-type members when a Deep Copy is created?
            // When a deep copy is created, new instances of all reference-type members are created for the new object. This means that the new object and the original object are completely independent, and changes made to the reference-type members in one object will not affect the other.
            #endregion
            #region e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //A deep copy is safer when copying a shipment and changing the copied shipment’s address without changing the original shipment’s address.
            #endregion
            #endregion
            #region Q3 Static Members
            #region a) What is a static field, and how is it different from an instance field?
            // A static field belongs to the class itself rather than any specific instance of the class. It is shared among all instances of the class, meaning that there is only one copy of the static field regardless of how many objects are created. In contrast, an instance field is unique to each object, and each instance has its own copy of the field.
            #endregion
            #region b) What is a static method? Can a static method directly access instance members?
            // A static method is a method that belongs to the class itself rather than any specific instance of the class. It can be called without creating an instance of the class. A static method cannot directly access instance members (fields or methods) because it does not have a reference to any specific object. To access instance members, a static method would need to create an instance of the class or receive an instance as a parameter.
            #endregion
            #region c) What is a static constructor, and when is it executed?
            // A static constructor is a special constructor that is used to initialize static members of a class. It is executed automatically by the runtime before any static members are accessed or any instances of the class are created. The static constructor is called only once, and it cannot take parameters or have access modifiers.
            #endregion
            #region d) What is a static class? Can you create an object from a static class?
            // A static class is a class that cannot be instantiated and can only contain static members (fields, methods, properties, etc.). You cannot create an object from a static class because it is designed to provide functionality that is not tied to any specific instance. All members of a static class are accessed directly through the class itself.
            #endregion
            #endregion
            #region Q4 Extension Methods
            #region a) What is an Extension Method?
            // An extension method is a static method that allows you to add new functionality to existing types (classes, structs, interfaces) without modifying their source code or creating a new derived type. Extension methods are defined in static classes and use the "this" keyword in the first parameter to specify the type they extend.
            #endregion
            #region b) What keyword must be used in the first parameter of an extension method?
            // The "this" keyword must be used in the first parameter of an extension method to indicate that the method is extending the specified type.
            #endregion
            #region c) Where must an extension method be declared?
            // An extension method must be declared in a static class. The static class serves as a container for the extension methods, and it can contain multiple extension methods for different types.
            #endregion
            #region d) Can an extension method access private members of the class it extends?
            // No, an extension method cannot access private members of the class it extends. Extension methods can only access public and protected members of the class, as they are defined outside the class and do not have access to its internal implementation details.
            #endregion
            #endregion
            #region Q5 Partial Classes and Partial Methods
            #region a) What is a Partial Class?
            // A partial class is a class whose definition can be split across multiple files. This allows developers to organize code better, especially in large projects, by separating different aspects of the class into different files. All parts of a partial class must use the "partial" keyword and have the same access level and namespace.
            #endregion
            #region b) Why would a developer split one class into multiple files?
            //  to improve code organization, maintainability, and readability. It allows different team members to work on separate parts of the class simultaneously without causing merge conflicts. Additionally, it can help separate auto-generated code from manually written code, making it easier to manage.
            #endregion
            #region c) What is a Partial Method?
            // A partial method is a method that is declared in one part of a partial class and can be optionally implemented in another part of the same partial class.  Partial methods are typically used to provide hooks for extending functionality without requiring a full implementation.
            #endregion
            #region d) What happens if a declared partial method has no implementation?
            // If a declared partial method has no implementation, the compiler removes its declaration and any calls to it during compilation. This means that there will be no performance overhead or runtime impact, as the method effectively does not exist in the compiled code.
            #endregion
            #endregion


        }
    }
}

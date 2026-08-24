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


        }
    }
}

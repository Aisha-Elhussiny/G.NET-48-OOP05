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

        }
    }
}

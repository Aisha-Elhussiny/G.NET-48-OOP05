using System;

namespace OOP05
{
    //3mlnaa class static 3ashan msh m7tagen nkhzen information mokhtalfa l kol object.
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine(
                "========================================"
            );
        }
        //3mlt da bdl ma a23od akrroo kol mra .

        public static void PrintSystemTitle()
        {
            PrintSeparator();

            Console.WriteLine(
                "Smart Delivery Management System"
            );

            PrintSeparator();
        }
        //estkhdmt el method ely 3mltaha fo2 3shan a3ml print l title bta3 el system w msh a23od akrr el code.
    }
}
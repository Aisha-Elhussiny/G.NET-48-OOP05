using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    //hawlet DeliveryAddress mn struct l class 3shan ykon refernce type w a2dr astkhdm el shallow copy w a share nfs el address.
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;


        public DeliveryAddress(
            string city,
            string street,
            int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }


        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }

}

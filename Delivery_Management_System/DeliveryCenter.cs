using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal struct DeliveryCenter
    {
        #region Fields
        Shipment[] shipments;
        int Size;
        int counter;

        #endregion

        #region Constructors


        public DeliveryCenter(int size)
        {
            Size = size;
            counter = 0;
            shipments = new Shipment[size];
        }
        public DeliveryCenter() : this(10)
        {

        }

        #endregion



        #region Indexers
        public Shipment this[int idx]
        {
            get
            {
                if (idx >= 0 && idx < Size)
                    return shipments[idx];
                return default;
            }
            set
            {
                if (idx >= 0 && idx < Size)
                    shipments[idx] = value;
            }
        }

        public Shipment this[string usercode]
        {
            get
            {
                foreach (Shipment ele in shipments)
                {
                    if (ele.TrackingCode == usercode)
                        return ele;
                }
                return default;
            }
        }
        #endregion

        #region Methods
        public bool AddShipment(Shipment ele)
        {
            if (counter < Size)
            {
                shipments[counter] = ele;
                counter++;
                return true;
            }
            return false;
        }
        #endregion



    }
}

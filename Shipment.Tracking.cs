namespace OOP05
{
    // This file contains only the tracking-related part of the same Shipment partial class.
    public abstract partial class Shipment
    {
        private string trackingStatus = "In Transit";
        //da msh static 3shan kol shipment 3ndo tracking status mo5talef 
        public string TrackingStatus
        {
            get
            {
                return trackingStatus;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingStatus = value;
                }
            }
        }

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }
        //bssbbha a2dr at3amel m3 el tracking 3n tare2 el Itrackable

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;

                OnTrackingStatusChanged(newStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);
        //da mogard declaration  w el implementation hykon f part tani mn el shipment class.
    }
}
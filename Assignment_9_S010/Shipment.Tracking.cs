namespace Assignment_6_S07
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; private set; } = "In Transit";

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("Tracking status cannot be empty.");

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        private void SetTrackingStatus(string status)
        {
            TrackingStatus = status;
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}

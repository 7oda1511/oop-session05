namespace SmartDeliverySystem
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; protected set; } = "In Transit";

        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}
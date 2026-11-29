namespace TailorTrackV.Models
{
    public class Enums
    {
        public enum AppointmentStatus
        {
            Pending,
            Approved,
            Completed,
            Cancelled
        }

        public enum OrderStatus
        {
            MeasurementTaken,
            Cutting,
            Sewing,
            ReadyForFitting,
            Finished,
            Claimed
        }
    }
}

namespace Application.DTOs.Stats
{
    public class StatsDto
    {
        public int TotalBuildings { get; set; }
        public int TotalLabs { get; set; }
        public int TotalCapacity { get; set; }
        public int AvailableDevices { get; set; }
        public int TotalSoftwares { get; set; }
        public int ActiveRequests { get; set; }
        public int AvailableLabs { get; set; }
        public int PendingRequests { get; set; }
        public int OpenReports { get; set; }
        public int LabsInMaintenance { get; set; }
    }
}
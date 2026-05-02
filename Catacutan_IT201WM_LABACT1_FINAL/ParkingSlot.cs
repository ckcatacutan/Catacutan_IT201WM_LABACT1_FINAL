namespace Catacutan_IT201WM_LABACT1_FINAL
{
    public class ParkingSlot
    {
        public string SlotId { get; set; }
        public bool IsOccupied { get; set; }
        public string OccupiedByPlate { get; set; }

        public ParkingSlot(string slotId)
        {
            SlotId = slotId;
            IsOccupied = false;
            OccupiedByPlate = "";
        }

        public void Occupy(string plateNumber)
        {
            IsOccupied = true;
            OccupiedByPlate = plateNumber;
        }

        public void Free()
        {
            IsOccupied = false;
            OccupiedByPlate = "";
        }

        public string GetStatus()
        {
            return IsOccupied
                ? $"{SlotId}: OCCUPIED ({OccupiedByPlate})"
                : $"{SlotId}: AVAILABLE";
        }
    }
}

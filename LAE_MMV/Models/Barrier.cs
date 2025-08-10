namespace LAE_MMV.Models
{
    /// <summary>
    /// Перемычка или барьер в горной выработке
    /// </summary>
    public class Barrier
    {
        public Guid Id { get; set; }
        public BarrierType Type { get; set; }
        public double Position { get; set; } // Позиция вдоль выработки (0-1)
        public double AirResistance { get; set; }
        public bool IsOpen { get; set; }

        public Barrier()
        {
            Id = Guid.NewGuid();
        }
    }

    public enum BarrierType
    {
        AirLock,
        FireDoor,
        Regulator,
        VentilationDoor,
        TemporaryWall
    }
}
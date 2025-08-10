using System.ComponentModel;

namespace LAE_MMV.Models
{
    /// <summary>
    /// Оборудование, установленное в горной выработке
    /// </summary>
    public class Equipment : INotifyPropertyChanged
    {
        private Guid _id;
        private string _name;
        private EquipmentType _type;
        private double _airResistance;
        private Point3D _position;
        private double _heatEmission;
        private double _powerConsumption;

        public Guid Id
        {
            get => _id;
            set => SetField(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public EquipmentType Type
        {
            get => _type;
            set => SetField(ref _type, value);
        }

        /// <summary>
        /// Аэродинамическое сопротивление оборудования
        /// </summary>
        public double AirResistance
        {
            get => _airResistance;
            set => SetField(ref _airResistance, value);
        }

        /// <summary>
        /// Позиция оборудования в выработке
        /// </summary>
        public Point3D Position
        {
            get => _position;
            set => SetField(ref _position, value);
        }

        /// <summary>
        /// Тепловыделение оборудования (Вт)
        /// </summary>
        public double HeatEmission
        {
            get => _heatEmission;
            set => SetField(ref _heatEmission, value);
        }

        /// <summary>
        /// Потребляемая мощность (кВт)
        /// </summary>
        public double PowerConsumption
        {
            get => _powerConsumption;
            set => SetField(ref _powerConsumption, value);
        }

        public Equipment()
        {
            Id = Guid.NewGuid();
            Position = new Point3D(0, 0, 0);
        }

        // Реализация INotifyPropertyChanged аналогично MineShaft
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) => /* ... */;
        protected bool SetField<T>(ref T field, T value, string propertyName = null) => /* ... */;
    }

    public enum EquipmentType
    {
        Ventilator,
        Conveyor,
        Pump,
        Transformer,
        Switchgear,
        Lighting,
        Sensor,
        Other
    }
}
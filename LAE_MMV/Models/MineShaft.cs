using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Media3D;

namespace LAE_MMV.Models
{
    /// <summary>
    /// Класс, представляющий горную выработку шахты
    /// </summary>
    public class MineShaft : INotifyPropertyChanged
    {
        private Guid _id;
        private string _name;
        private Point3D _startPoint;
        private Point3D _endPoint;
        private double _crossSectionArea;
        private double _roughness;
        private double _methaneEmission;
        private int _peopleCount;
        private double _inclinationAngle;
        private double _rotationAngle;
        private ShaftLiningType _liningType;
        private List<Equipment> _equipment;
        private double _temperature;
        private double _airVelocity;
        private bool _hasAirflowReversal;
        private List<Barrier> _barriers;

        /// <summary>
        /// Уникальный идентификатор выработки
        /// </summary>
        public Guid Id
        {
            get => _id;
            set => SetField(ref _id, value);
        }

        /// <summary>
        /// Наименование выработки
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        /// <summary>
        /// Начальная точка выработки в 3D пространстве
        /// </summary>
        public Point3D StartPoint
        {
            get => _startPoint;
            set => SetField(ref _startPoint, value);
        }

        /// <summary>
        /// Конечная точка выработки в 3D пространстве
        /// </summary>
        public Point3D EndPoint
        {
            get => _endPoint;
            set => SetField(ref _endPoint, value);
        }

        /// <summary>
        /// Площадь поперечного сечения (м²)
        /// </summary>
        public double CrossSectionArea
        {
            get => _crossSectionArea;
            set => SetField(ref _crossSectionArea, value);
        }

        /// <summary>
        /// Коэффициент шероховатости стенок
        /// </summary>
        public double Roughness
        {
            get => _roughness;
            set => SetField(ref _roughness, value);
        }

        /// <summary>
        /// Интенсивность выделения метана (м³/мин)
        /// </summary>
        public double MethaneEmission
        {
            get => _methaneEmission;
            set => SetField(ref _methaneEmission, value);
        }

        /// <summary>
        /// Количество людей в выработке
        /// </summary>
        public int PeopleCount
        {
            get => _peopleCount;
            set => SetField(ref _peopleCount, value);
        }

        /// <summary>
        /// Угол наклона выработки (градусы)
        /// </summary>
        public double InclinationAngle
        {
            get => _inclinationAngle;
            set => SetField(ref _inclinationAngle, value);
        }

        /// <summary>
        /// Угол поворота выработки (градусы)
        /// </summary>
        public double RotationAngle
        {
            get => _rotationAngle;
            set => SetField(ref _rotationAngle, value);
        }

        /// <summary>
        /// Тип крепления выработки
        /// </summary>
        public ShaftLiningType LiningType
        {
            get => _liningType;
            set => SetField(ref _liningType, value);
        }

        /// <summary>
        /// Оборудование, установленное в выработке
        /// </summary>
        public List<Equipment> Equipment
        {
            get => _equipment ??= new List<Equipment>();
            set => SetField(ref _equipment, value);
        }

        /// <summary>
        /// Температура воздуха в выработке (°C)
        /// </summary>
        public double Temperature
        {
            get => _temperature;
            set => SetField(ref _temperature, value);
        }

        /// <summary>
        /// Скорость воздушного потока (м/с)
        /// </summary>
        public double AirVelocity
        {
            get => _airVelocity;
            set => SetField(ref _airVelocity, value);
        }

        /// <summary>
        /// Флаг наличия реверсии воздушного потока
        /// </summary>
        public bool HasAirflowReversal
        {
            get => _hasAirflowReversal;
            set => SetField(ref _hasAirflowReversal, value);
        }

        /// <summary>
        /// Перемычки и барьеры в выработке
        /// </summary>
        public List<Barrier> Barriers
        {
            get => _barriers ??= new List<Barrier>();
            set => SetField(ref _barriers, value);
        }

        /// <summary>
        /// Длина выработки (вычисляемое свойство)
        /// </summary>
        public double Length => CalculateLength();

        public MineShaft()
        {
            Id = Guid.NewGuid();
            StartPoint = new Point3D(0, 0, 0);
            EndPoint = new Point3D(10, 0, 0);
            CrossSectionArea = 10;
            Roughness = 0.02;
            LiningType = ShaftLiningType.Concrete;
        }

        private double CalculateLength()
        {
            double dx = EndPoint.X - StartPoint.X;
            double dy = EndPoint.Y - StartPoint.Y;
            double dz = EndPoint.Z - StartPoint.Z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
using System.Collections.Generic;
using System.ComponentModel;

namespace LAE_MMV.Models
{
    /// <summary>
    /// Полная модель угольной шахты
    /// </summary>
    public class MineModel : INotifyPropertyChanged
    {
        private string _mineName;
        private List<MineShaft> _shafts;
        private CalculationParameters _parameters;
        private Dictionary<Guid, CalculationResult> _results;

        public string MineName
        {
            get => _mineName;
            set => SetField(ref _mineName, value);
        }

        public List<MineShaft> Shafts
        {
            get => _shafts ??= new List<MineShaft>();
            set => SetField(ref _shafts, value);
        }

        public CalculationParameters Parameters
        {
            get => _parameters ??= new CalculationParameters();
            set => SetField(ref _parameters, value);
        }

        public Dictionary<Guid, CalculationResult> Results
        {
            get => _results ??= new Dictionary<Guid, CalculationResult>();
            set => SetField(ref _results, value);
        }

        // Реализация INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) => /* ... */;
        protected bool SetField<T>(ref T field, T value, string propertyName = null) => /* ... */;
    }
}
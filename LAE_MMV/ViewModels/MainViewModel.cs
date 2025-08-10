using LAE_MMV.Models;
using LAE_MMV.Services;
using HelixToolkit.Wpf;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Collections.Generic;

namespace LAE_MMV.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly MineModelService _mineModelService;
        private readonly CalculationService _calculationService;
        private readonly FileService _fileService;
        private readonly DialogService _dialogService;

        // Основные данные
        private MineModel _currentModel;
        private MineShaft _selectedShaft;
        private Model3D _mineVisualModel;
        private bool _isModelLoading;

        // Состояние приложения
        private string _statusMessage = "Готов";
        private double _calculationProgress;
        private bool _hasUnsavedChanges;
        private string _currentFileName;

        public MainViewModel()
        {
            // Инициализация сервисов
            _mineModelService = new MineModelService();
            _calculationService = new CalculationService();
            _fileService = new FileService();
            _dialogService = new DialogService();

            // Инициализация коллекций
            Shafts = new ObservableCollection<MineShaft>();
            CalculationResults = new ObservableCollection<CalculationResult>();
            EquipmentList = new ObservableCollection<Equipment>();
            BarriersList = new ObservableCollection<Barrier>();

            // Инициализация команд
            InitializeCommands();

            // Создание нового проекта по умолчанию
            CreateNewProject();
        }

        #region Свойства

        public ObservableCollection<MineShaft> Shafts { get; }
        public ObservableCollection<CalculationResult> CalculationResults { get; }
        public ObservableCollection<Equipment> EquipmentList { get; }
        public ObservableCollection<Barrier> BarriersList { get; }

        public MineShaft SelectedShaft
        {
            get => _selectedShaft;
            set
            {
                if (SetField(ref _selectedShaft, value))
                {
                    UpdateEquipmentList();
                    UpdateBarriersList();
                    OnPropertyChanged(nameof(HasSelectedShaft));
                }
            }
        }

        public bool HasSelectedShaft => SelectedShaft != null;

        public Model3D MineVisualModel
        {
            get => _mineVisualModel;
            private set => SetField(ref _mineVisualModel, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        public double CalculationProgress
        {
            get => _calculationProgress;
            set => SetField(ref _calculationProgress, value);
        }

        public bool HasUnsavedChanges
        {
            get => _hasUnsavedChanges;
            set => SetField(ref _hasUnsavedChanges, value);
        }

        public string WindowTitle => $"LAE MMV - {(_currentFileName ?? "Новый проект")}" +
                                   (HasUnsavedChanges ? " *" : "");

        #endregion

        #region Команды

        public ICommand NewProjectCommand { get; private set; }
        public ICommand OpenProjectCommand { get; private set; }
        public ICommand SaveProjectCommand { get; private set; }
        public ICommand SaveAsProjectCommand { get; private set; }
        public ICommand ExitCommand { get; private set; }
        public ICommand AddShaftCommand { get; private set; }
        public ICommand EditShaftCommand { get; private set; }
        public ICommand RemoveShaftCommand { get; private set; }
        public ICommand AddEquipmentCommand { get; private set; }
        public ICommand RemoveEquipmentCommand { get; private set; }
        public ICommand AddBarrierCommand { get; private set; }
        public ICommand RemoveBarrierCommand { get; private set; }
        public ICommand CalculateAirflowCommand { get; private set; }
        public ICommand CalculateFireStabilityCommand { get; private set; }
        public ICommand CalculateReversalCommand { get; private set; }
        public ICommand CalculateAllCommand { get; private set; }
        public ICommand GenerateReportCommand { get; private set; }
        public ICommand Show3DModelCommand { get; private set; }
        public ICommand ShowGraphsCommand { get; private set; }

        private void InitializeCommands()
        {
            NewProjectCommand = new RelayCommand(CreateNewProject);
            OpenProjectCommand = new RelayCommand(async () => await OpenProjectAsync());
            SaveProjectCommand = new RelayCommand(async () => await SaveProjectAsync(),
                () => HasUnsavedChanges && _currentFileName != null);
            SaveAsProjectCommand = new RelayCommand(async () => await SaveAsProjectAsync());
            ExitCommand = new RelayCommand(ExitApplication);

            AddShaftCommand = new RelayCommand(AddNewShaft);
            EditShaftCommand = new RelayCommand(EditSelectedShaft,
                () => HasSelectedShaft);
            RemoveShaftCommand = new RelayCommand(RemoveSelectedShaft,
                () => HasSelectedShaft);

            AddEquipmentCommand = new RelayCommand(AddEquipmentToShaft,
                () => HasSelectedShaft);
            RemoveEquipmentCommand = new RelayCommand(RemoveSelectedEquipment,
                () => SelectedEquipment != null);

            AddBarrierCommand = new RelayCommand(AddBarrierToShaft,
                () => HasSelectedShaft);
            RemoveBarrierCommand = new RelayCommand(RemoveSelectedBarrier,
                () => SelectedBarrier != null);

            CalculateAirflowCommand = new RelayCommand(async () =>
                await CalculateAirflowAsync());
            CalculateFireStabilityCommand = new RelayCommand(async () =>
                await CalculateFireStabilityAsync());
            CalculateReversalCommand = new RelayCommand(async () =>
                await CalculateReversalAsync());
            CalculateAllCommand = new RelayCommand(async () =>
                await CalculateAllAsync());

            GenerateReportCommand = new RelayCommand(GenerateReport);
            Show3DModelCommand = new RelayCommand(Show3DModel);
            ShowGraphsCommand = new RelayCommand(ShowGraphs);
        }

        #endregion

        #region Методы работы с проектом

        private void CreateNewProject()
        {
            _currentModel = new MineModel
            {
                MineName = "Новый проект",
                Parameters = new CalculationParameters()
            };

            Shafts.Clear();
            CalculationResults.Clear();
            EquipmentList.Clear();
            BarriersList.Clear();

            _currentFileName = null;
            HasUnsavedChanges = false;
            StatusMessage = "Создан новый проект";

            RefreshVisualModel();
        }

        private async Task OpenProjectAsync()
        {
            try
            {
                var filePath = _dialogService.ShowOpenFileDialog("Файлы проекта LAE MMV|*.laemm");
                if (string.IsNullOrEmpty(filePath)) return;

                _isModelLoading = true;
                StatusMessage = "Загрузка проекта...";

                _currentModel = await _fileService.LoadProjectAsync(filePath);
                _currentFileName = filePath;

                // Обновление коллекций
                Shafts.Clear();
                foreach (var shaft in _currentModel.Shafts)
                {
                    Shafts.Add(shaft);
                }

                CalculationResults.Clear();
                HasUnsavedChanges = false;

                StatusMessage = $"Проект загружен: {Path.GetFileName(filePath)}";
                RefreshVisualModel();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки проекта: {ex.Message}");
                StatusMessage = "Ошибка загрузки проекта";
            }
            finally
            {
                _isModelLoading = false;
            }
        }

        private async Task SaveProjectAsync()
        {
            if (string.IsNullOrEmpty(_currentFileName))
            {
                await SaveAsProjectAsync();
                return;
            }

            try
            {
                StatusMessage = "Сохранение проекта...";
                await _fileService.SaveProjectAsync(_currentModel, _currentFileName);
                HasUnsavedChanges = false;
                StatusMessage = $"Проект сохранен: {Path.GetFileName(_currentFileName)}";
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка сохранения проекта: {ex.Message}");
                StatusMessage = "Ошибка сохранения проекта";
            }
        }

        private async Task SaveAsProjectAsync()
        {
            try
            {
                var filePath = _dialogService.ShowSaveFileDialog("Файлы проекта LAE MMV|*.laemm");
                if (string.IsNullOrEmpty(filePath)) return;

                _currentFileName = filePath;
                await SaveProjectAsync();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка сохранения проекта: {ex.Message}");
                StatusMessage = "Ошибка сохранения проекта";
            }
        }

        private void ExitApplication()
        {
            if (CheckUnsavedChanges())
            {
                Application.Current.Shutdown();
            }
        }

        private bool CheckUnsavedChanges()
        {
            if (!HasUnsavedChanges) return true;

            var result = _dialogService.ShowConfirmation(
                "Есть несохраненные изменения. Закрыть без сохранения?",
                "Подтверждение");

            return result == MessageBoxResult.Yes;
        }

        #endregion

        #region Методы работы с выработками

        private void AddNewShaft()
        {
            var newShaft = new MineShaft
            {
                Name = $"Выработка {Shafts.Count + 1}",
                StartPoint = new Point3D(0, 0, 0),
                EndPoint = new Point3D(100, 0, 0),
                CrossSectionArea = 10,
                Roughness = 0.02,
                MethaneEmission = 0.5,
                LiningType = ShaftLiningType.Concrete
            };

            Shafts.Add(newShaft);
            _currentModel.Shafts.Add(newShaft);
            SelectedShaft = newShaft;
            HasUnsavedChanges = true;
            StatusMessage = "Добавлена новая выработка";

            RefreshVisualModel();
        }

        private void EditSelectedShaft()
        {
            if (SelectedShaft == null) return;

            // Здесь можно открыть окно редактирования с более детальными параметрами
            HasUnsavedChanges = true;
            StatusMessage = "Параметры выработки изменены";

            RefreshVisualModel();
        }

        private void RemoveSelectedShaft()
        {
            if (SelectedShaft == null) return;

            var result = _dialogService.ShowConfirmation(
                $"Удалить выработку '{SelectedShaft.Name}'?",
                "Подтверждение удаления");

            if (result == MessageBoxResult.Yes)
            {
                _currentModel.Shafts.Remove(SelectedShaft);
                Shafts.Remove(SelectedShaft);
                SelectedShaft = null;
                HasUnsavedChanges = true;
                StatusMessage = "Выработка удалена";

                RefreshVisualModel();
            }
        }

        #endregion

        #region Методы работы с оборудованием и перемычками

        public Equipment SelectedEquipment { get; set; }
        public Barrier SelectedBarrier { get; set; }

        private void UpdateEquipmentList()
        {
            EquipmentList.Clear();
            if (SelectedShaft != null)
            {
                foreach (var equipment in SelectedShaft.Equipment)
                {
                    EquipmentList.Add(equipment);
                }
            }
        }

        private void UpdateBarriersList()
        {
            BarriersList.Clear();
            if (SelectedShaft != null)
            {
                foreach (var barrier in SelectedShaft.Barriers)
                {
                    BarriersList.Add(barrier);
                }
            }
        }

        private void AddEquipmentToShaft()
        {
            if (SelectedShaft == null) return;

            var newEquipment = new Equipment
            {
                Name = $"Оборудование {EquipmentList.Count + 1}",
                Type = EquipmentType.Other,
                Position = new Point3D(50, 0, 0),
                AirResistance = 0.1
            };

            SelectedShaft.Equipment.Add(newEquipment);
            EquipmentList.Add(newEquipment);
            HasUnsavedChanges = true;
            StatusMessage = "Добавлено новое оборудование";

            RefreshVisualModel();
        }

        private void RemoveSelectedEquipment()
        {
            if (SelectedEquipment == null) return;

            SelectedShaft.Equipment.Remove(SelectedEquipment);
            EquipmentList.Remove(SelectedEquipment);
            SelectedEquipment = null;
            HasUnsavedChanges = true;
            StatusMessage = "Оборудование удалено";

            RefreshVisualModel();
        }

        private void AddBarrierToShaft()
        {
            if (SelectedShaft == null) return;

            var newBarrier = new Barrier
            {
                Type = BarrierType.VentilationDoor,
                Position = 0.5,
                AirResistance = 5.0,
                IsOpen = true
            };

            SelectedShaft.Barriers.Add(newBarrier);
            BarriersList.Add(newBarrier);
            HasUnsavedChanges = true;
            StatusMessage = "Добавлена новая перемычка";

            RefreshVisualModel();
        }

        private void RemoveSelectedBarrier()
        {
            if (SelectedBarrier == null) return;

            SelectedShaft.Barriers.Remove(SelectedBarrier);
            BarriersList.Remove(SelectedBarrier);
            SelectedBarrier = null;
            HasUnsavedChanges = true;
            StatusMessage = "Перемычка удалена";

            RefreshVisualModel();
        }

        #endregion

        #region Методы расчетов

        private async Task CalculateAirflowAsync()
        {
            try
            {
                StatusMessage = "Расчет воздушного потока...";
                CalculationProgress = 0;

                var results = await _calculationService.CalculateAirflowAsync(
                    _currentModel.Shafts,
                    _currentModel.Parameters,
                    new Progress<double>(p => CalculationProgress = p));

                UpdateCalculationResults(results);
                StatusMessage = "Расчет воздушного потока завершен";
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка расчета: {ex.Message}");
                StatusMessage = "Ошибка расчета воздушного потока";
            }
            finally
            {
                CalculationProgress = 0;
            }
        }

        private async Task CalculateFireStabilityAsync()
        {
            try
            {
                StatusMessage = "Расчет устойчивости при пожаре...";
                CalculationProgress = 0;

                var results = await _calculationService.CalculateFireStabilityAsync(
                    _currentModel.Shafts,
                    _currentModel.Parameters,
                    new Progress<double>(p => CalculationProgress = p));

                UpdateCalculationResults(results);
                StatusMessage = "Расчет устойчивости при пожаре завершен";
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка расчета: {ex.Message}");
                StatusMessage = "Ошибка расчета устойчивости при пожаре";
            }
            finally
            {
                CalculationProgress = 0;
            }
        }

        private async Task CalculateReversalAsync()
        {
            try
            {
                StatusMessage = "Расчет реверсии воздушного потока...";
                CalculationProgress = 0;

                var results = await _calculationService.CalculateReversalAsync(
                    _currentModel.Shafts,
                    _currentModel.Parameters,
                    new Progress<double>(p => CalculationProgress = p));

                UpdateCalculationResults(results);
                StatusMessage = "Расчет реверсии воздушного потока завершен";
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка расчета: {ex.Message}");
                StatusMessage = "Ошибка расчета реверсии воздушного потока";
            }
            finally
            {
                CalculationProgress = 0;
            }
        }

        private async Task CalculateAllAsync()
        {
            try
            {
                StatusMessage = "Выполнение всех расчетов...";
                CalculationProgress = 0;

                var results = await _calculationService.CalculateAllAsync(
                    _currentModel,
                    new Progress<double>(p => CalculationProgress = p));

                UpdateCalculationResults(results);
                StatusMessage = "Все расчеты завершены";
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка расчета: {ex.Message}");
                StatusMessage = "Ошибка выполнения расчетов";
            }
            finally
            {
                CalculationProgress = 0;
            }
        }

        private void UpdateCalculationResults(IEnumerable<CalculationResult> results)
        {
            CalculationResults.Clear();
            foreach (var result in results)
            {
                CalculationResults.Add(result);
            }
            HasUnsavedChanges = true;
        }

        #endregion

        #region Визуализация и отчеты

        private void RefreshVisualModel()
        {
            if (_isModelLoading) return;

            MineVisualModel = _mineModelService.BuildModel(_currentModel.Shafts);
            OnPropertyChanged(nameof(WindowTitle));
        }

        private void Show3DModel()
        {
            // Дополнительная логика для отображения 3D модели
            StatusMessage = "3D модель обновлена";
        }

        private void ShowGraphs()
        {
            // Логика отображения графиков
            StatusMessage = "Построение графиков";
        }

        private void GenerateReport()
        {
            try
            {
                var reportPath = _dialogService.ShowSaveFileDialog(
                    "Отчеты PDF|*.pdf",
                    "Сохранить отчет");

                if (!string.IsNullOrEmpty(reportPath))
                {
                    ReportService.GenerateReport(_currentModel, CalculationResults, reportPath);
                    StatusMessage = $"Отчет сохранен: {Path.GetFileName(reportPath)}";
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка генерации отчета: {ex.Message}");
                StatusMessage = "Ошибка генерации отчета";
            }
        }

        #endregion
    }
}
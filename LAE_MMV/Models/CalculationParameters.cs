namespace LAE_MMV.Models
{
    /// <summary>
    /// Параметры для выполнения расчетов
    /// </summary>
    public class CalculationParameters
    {
        /// <summary>
        /// Атмосферное давление (Па)
        /// </summary>
        public double AtmosphericPressure { get; set; } = 101325;

        /// <summary>
        /// Температура наружного воздуха (°C)
        /// </summary>
        public double OutsideTemperature { get; set; } = 20;

        /// <summary>
        /// Плотность воздуха (кг/м³)
        /// </summary>
        public double AirDensity { get; set; } = 1.2;

        /// <summary>
        /// Вязкость воздуха (Па·с)
        /// </summary>
        public double AirViscosity { get; set; } = 1.81e-5;

        /// <summary>
        /// Удельная теплоемкость воздуха (Дж/(кг·К))
        /// </summary>
        public double AirHeatCapacity { get; set; } = 1005;

        /// <summary>
        /// Коэффициент теплопередачи через породу (Вт/(м·К))
        /// </summary>
        public double RockHeatTransferCoefficient { get; set; } = 2.5;

        /// <summary>
        /// Температура породы (°C)
        /// </summary>
        public double RockTemperature { get; set; } = 45;
    }
}
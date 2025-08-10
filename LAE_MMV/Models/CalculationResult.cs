namespace LAE_MMV.Models
{
    /// <summary>
    /// Результаты расчетов для выработки
    /// </summary>
    public class CalculationResult
    {
        public Guid ShaftId { get; set; }

        /// <summary>
        /// Расчетный расход воздуха (м³/с)
        /// </summary>
        public double Airflow { get; set; }

        /// <summary>
        /// Потери давления (Па)
        /// </summary>
        public double PressureLoss { get; set; }

        /// <summary>
        /// Коэффициент устойчивости при пожаре
        /// </summary>
        public double FireStabilityFactor { get; set; }

        /// <summary>
        /// Вероятность реверсии воздушного потока
        /// </summary>
        public double ReversalProbability { get; set; }

        /// <summary>
        /// Температура воздуха на выходе (°C)
        /// </summary>
        public double OutletTemperature { get; set; }

        /// <summary>
        /// Концентрация метана на выходе (%)
        /// </summary>
        public double MethaneConcentration { get; set; }
    }
}
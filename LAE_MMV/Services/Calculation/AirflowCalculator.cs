using LAE_MMV.Models;
using System;
using System.Threading.Tasks;

namespace LAE_MMV.Services.Calculation
{
    public class AirflowCalculator : IAirflowCalculator
    {
        public async Task<AirflowResult> CalculateAsync(MineShaft shaft, CalculationParameters parameters)
        {
            return await Task.Run(() =>
            {
                // 1. Расчет длины выработки
                var length = CalculateLength(shaft);

                // 2. Расчет эквивалентного диаметра
                var diameter = CalculateEquivalentDiameter(shaft.CrossSectionArea);

                // 3. Расчет коэффициента сопротивления
                var lambda = CalculateFrictionCoefficient(shaft.Roughness, diameter);

                // 4. Расчет потерь давления
                var pressureLoss = CalculatePressureLoss(lambda, length, diameter, parameters.AirDensity);

                // 5. Расчет расхода воздуха
                var airflow = CalculateAirflow(shaft, pressureLoss);

                return new AirflowResult
                {
                    ShaftId = shaft.Id,
                    Airflow = airflow,
                    PressureLoss = pressureLoss,
                    Velocity = airflow / shaft.CrossSectionArea
                };
            });
        }

        private double CalculateLength(MineShaft shaft)
        {
            var dx = shaft.EndPoint.X - shaft.StartPoint.X;
            var dy = shaft.EndPoint.Y - shaft.StartPoint.Y;
            var dz = shaft.EndPoint.Z - shaft.StartPoint.Z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        private double CalculateEquivalentDiameter(double area)
        {
            // Для круглого сечения
            return 2 * Math.Sqrt(area / Math.PI);
        }

        private double CalculateFrictionCoefficient(double roughness, double diameter)
        {
            // Формула Альтшуля
            return 0.11 * Math.Pow((roughness / diameter + 68 / parameters.ReynoldsNumber), 0.25);
        }

        // ... остальные методы расчета
    }
}
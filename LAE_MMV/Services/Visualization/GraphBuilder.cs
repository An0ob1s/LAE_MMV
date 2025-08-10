using LAE_MMV.Models;
using OxyPlot;
using OxyPlot.Series;
using System.Collections.Generic;
using System.Linq;

namespace LAE_MMV.Services.Visualization
{
    public class GraphBuilder : IGraphBuilder
    {
        public PlotModel CreatePressureGraph(IEnumerable<CalculationResult> results)
        {
            var model = new PlotModel { Title = "Распределение давления" };

            var series = new LineSeries
            {
                Title = "Потери давления",
                MarkerType = MarkerType.Circle
            };

            foreach (var result in results.OrderBy(r => r.ShaftName))
            {
                series.Points.Add(new DataPoint(
                    x: results.ToList().IndexOf(result),
                    y: result.PressureLoss));
            }

            model.Series.Add(series);
            return model;
        }

        // ... другие методы построения графиков
    }
}
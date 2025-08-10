using HelixToolkit.Wpf;
using LAE_MMV.Models;
using System.Windows.Media.Media3D;

namespace LAE_MMV.Services.Visualization
{
    public class MineVisualizer : IMineVisualizer
    {
        public Model3DGroup BuildModel(IEnumerable<MineShaft> shafts)
        {
            var modelGroup = new Model3DGroup();

            foreach (var shaft in shafts)
            {
                var material = GetMaterialForShaft(shaft);
                var geometry = BuildShaftGeometry(shaft);

                modelGroup.Children.Add(new GeometryModel3D
                {
                    Geometry = geometry,
                    Material = material,
                    BackMaterial = material
                });
            }

            return modelGroup;
        }

        private MeshGeometry3D BuildShaftGeometry(MineShaft shaft)
        {
            // Создание 3D геометрии выработки
            var builder = new MeshBuilder();

            // Построение трубчатой геометрии
            builder.AddTube(
                path: new[] { shaft.StartPoint, shaft.EndPoint },
                diameter: CalculateDiameter(shaft.CrossSectionArea),
                thetaDiv: 12);

            return builder.ToMesh();
        }

        // ... вспомогательные методы
    }
}
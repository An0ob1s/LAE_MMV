namespace LAE_MMV.Models
{
    /// <summary>
    /// Точка в трехмерном пространстве
    /// </summary>
    public class Point3D
    {
        /// <summary>
        /// Координата по оси X (метры)
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Координата по оси Y (метры)
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Координата по оси Z (метры)
        /// </summary>
        public double Z { get; set; }

        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// Преобразование в строку для отладки
        /// </summary>
        public override string ToString() => $"X: {X:F2}, Y: {Y:F2}, Z: {Z:F2}";
    }
}
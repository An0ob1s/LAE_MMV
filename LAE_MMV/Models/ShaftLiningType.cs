namespace LAE_MMV.Models
{
    /// <summary>
    /// Тип крепления горной выработки
    /// </summary>
    public enum ShaftLiningType
    {
        /// <summary>
        /// Без крепления
        /// </summary>
        None,

        /// <summary>
        /// Деревянное крепление
        /// </summary>
        Wood,

        /// <summary>
        /// Металлическое крепление
        /// </summary>
        Metal,

        /// <summary>
        /// Бетонное крепление
        /// </summary>
        Concrete,

        /// <summary>
        /// Анкерное крепление
        /// </summary>
        Anchor,

        /// <summary>
        /// Комбинированное крепление
        /// </summary>
        Combined
    }
}
namespace Server.Model
{
    /// <summary>
    /// Фильтр
    /// </summary>
    public class FilterItem
    {
        /// <summary>
        /// Поле
        /// </summary>
        public required string Field { get; set; }

        /// <summary>
        /// Оператор
        /// </summary>
        public required string Operator { get; set; }

        /// <summary>
        /// Значение
        /// </summary>
        public required string Value { get; set; }
    }
}

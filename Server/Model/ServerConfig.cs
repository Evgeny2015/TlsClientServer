namespace Server.Model
{
    /// <summary>
    /// Конфигурация сервера
    /// </summary>
    public class ServerConfig
    {
        /// <summary>
        /// Адрес
        /// </summary>
        public required string ListenAddr { get; set; }

        /// <summary>
        /// Порт
        /// </summary>
        public int ListenPort { get; set; }

        /// <summary>
        /// Использовать TLS
        /// </summary>
        public bool TlsEnabled { get; set; }

        /// <summary>
        /// Сертификат
        /// </summary>
        public required string TlsCrt { get; set; }

        /// <summary>
        /// Ключ
        /// </summary>
        public required string TlsKey { get; set; }

        /// <summary>
        /// Список фильтров
        /// </summary>
        public required List<FilterItem> Filters { get; set; }
    }
}

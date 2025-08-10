namespace Client.Model
{
    /// <summary>
    /// Конфигурация клиента
    /// </summary>
    public class ClientConfig
    {
        /// <summary>
        /// Путь и название файла JSON
        /// </summary>
        public required string InputPath { get; set; }

        /// <summary>
        /// Адрес сервера
        /// </summary>
        public required string ServerHost { get; set; }

        /// <summary>
        /// Порт сервера
        /// </summary>
        public int ServerPort { get; set; }

        /// <summary>
        /// разрешен
        /// </summary>
        public bool TlsEnabled { get; set; }

        /// <summary>
        /// Валидация сертификата
        /// </summary>
        public bool TlsValidateCert { get; set; }
    }
}

namespace TaskManager.Common;

public static class Constants
{
    public static class Database
    {
        public const string DefaultHost = "localhost";
        public const int DefaultPort = 5432;
        public const string DefaultDatabase = "taskmanagerdb";
        public const string DefaultUsername = "postgres";
        public const string DefaultPassword = "postgres";
        public const string MasterDatabase = "postgres";
        
        public const int TitleMaxLength = 200;
    }
    
    public static class Sql
    {
        public const string TableName = "tasks";
        public const string SelectAllColumns = "id as Id, title as Title, description as Description, iscompleted as IsCompleted, createdat as CreatedAt";
    }

    public static class Messages
    {
        public const string DatabaseNotFound = "Строка подключения не найдена в appsettings.json";
        public const string UsingDefaultConnection = "Используется значение по умолчанию: localhost:5432";
        public const string DatabaseInitStarted = "Инициализация базы данных...";
        public const string DatabaseInitSuccess = "[OK] База данных и таблицы успешно инициализированы";
        public const string CriticalError = "Критическая ошибка при инициализации базы данных:";
        public const string PressKeyToExit = "Нажмите любую клавишу для выхода...";
        public const string PressKeyToContinue = "Нажмите любую клавишу для продолжения...";
        public const string Goodbye = "До свидания!";
        public const string InvalidChoice = "Неверный выбор. Попробуйте снова.";
        public const string TitleCannotBeEmpty = "Название не может быть пустым.";
        public const string TaskNotFound = "Задача с ID {0} не найдена.";
        public const string TaskListEmpty = "Список задач пуст.";
        public const string DeletionCancelled = "Удаление отменено.";
        public const string InvalidIdFormat = "Ошибка: Неверный формат ID.";
    }

    public static class UserInput
    {
        public static readonly string[] YesResponses = { "y", "yes", "да", "д" };
        public const string ExitChoice = "5";
    }
}

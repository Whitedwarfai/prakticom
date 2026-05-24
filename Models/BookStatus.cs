namespace LibrarySystem.Models;

public enum BookStatus
{
    Available,      // В наличии
    Borrowed,       // Выдана читателю
    Reserved,       // Зарезервирована
    Lost,           // Утеряна
    UnderRepair     // На реставрации
}
namespace RecipeHub.Application.Interfaces.Repositories;

/// <summary>
/// Generické rozhraní repozitáře pro přístup k datům entit.
/// Definuje základní CRUD operace v asynchronním provedení.
/// </summary>
/// <typeparam name="T">Typ doménové entity.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>Vrátí entitu podle primárního klíče nebo null, pokud neexistuje.</summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>Vrátí všechny entity daného typu.</summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>Přidá novou entitu k persistenci.</summary>
    Task AddAsync(T entity);

    /// <summary>Označí entitu jako modifikovanou.</summary>
    void Update(T entity);

    /// <summary>Označí entitu k odstranění.</summary>
    void Delete(T entity);

    /// <summary>Uloží všechny provedené změny do databáze.</summary>
    Task SaveAsync();
}

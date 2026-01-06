// modele/IRepository.cs
namespace ProiectOOP.modele;

public interface IRepository<T>
{
    void Add(T entitate);
    void Update(T entitate);
    void Delete(int id);
    T GetById(int id);
    List<T> GetAll();
    void SaveToFile(string filePath);
    void LoadFromFile(string filePath);
}
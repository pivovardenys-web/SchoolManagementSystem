namespace SchoolManagementSystem.Repositories
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);
        T Create(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
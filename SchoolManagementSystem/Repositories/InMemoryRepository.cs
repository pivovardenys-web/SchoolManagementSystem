namespace SchoolManagementSystem.Repositories
{
    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _items = new();
        private int _nextId = 1;

        public IEnumerable<T> GetAll() => _items;

        public T? GetById(int id)
        {
            var prop = typeof(T).GetProperty("Id");
            return _items.FirstOrDefault(x => (int)prop!.GetValue(x)! == id);
        }

        public T Create(T entity)
        {
            typeof(T).GetProperty("Id")!.SetValue(entity, _nextId++);
            _items.Add(entity);
            return entity;
        }

        public void Update(T entity)
        {
            var id = (int)typeof(T).GetProperty("Id")!.GetValue(entity)!;
            var existing = GetById(id);
            if (existing == null) return;

            _items.Remove(existing);
            _items.Add(entity);
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null)
                _items.Remove(entity);
        }
    }
}
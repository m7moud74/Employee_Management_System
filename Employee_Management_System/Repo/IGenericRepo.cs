using System.Linq.Expressions;

namespace Employee_Management_System.Repo
{
    public interface IGenericRepo< T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        IQueryable<T> GetWithIncludes(params Expression<Func<T, object>>[] includes);
        public IQueryable<T> GetWithIncludes(params string[] includeProperties);

        void Save();
    }
}

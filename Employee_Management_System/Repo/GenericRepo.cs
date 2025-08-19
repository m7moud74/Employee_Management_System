
using Employee_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Linq.Expressions;

namespace Employee_Management_System.Repo
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        AppDbContext con;

        public GenericRepo(AppDbContext appContext)
        {
            con = appContext;
        }

        
        public void Add(T entity)
        {
           con.Set<T>().Add(entity);
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            con.Remove(entity);
        }

        public IEnumerable<T> GetAll()
        {
           return con.Set<T>().ToList(); 
        }

        public T GetById(int id)
        {
            return con.Set<T>().Find(id);
        }

        public IQueryable<T> GetWithIncludes(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = con.Set<T>();

            foreach (var includeProperty in includes)
            {
                query = query.Include(includeProperty);
            }

            return query;
        }
        public IQueryable<T> GetWithIncludes(params string[] includeProperties)
        {
            IQueryable<T> query = con.Set<T>();

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return query;
        }


        public void Save()
        {
           
            con.SaveChanges();
        }

        public void Update(T entity)
        {
          con.Set<T>().Update(entity);
        }
    }
    
}

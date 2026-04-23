using Infraestructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructure.Repository
{
    public class GeneralRepository<T> where T :class
    {
        private readonly MyDataContext _context;
        public GeneralRepository(MyDataContext context)
        {
            _context = context;
        }
        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T GetById (int id)
        {
            return _context.Set<T>().Find(id);
        }

        public T Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
            return entity;
        }

        public bool Update (T entity)
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
            return true;
        }
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();

        }
        public IQueryable<T> Query()
        {
            return _context.Set<T>();
        }
    }
}

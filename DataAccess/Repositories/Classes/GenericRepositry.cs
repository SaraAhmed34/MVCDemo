using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models;
using Demo.DataAccess.Models.Shared;
using Demo.DataAccess.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Repositories.Classes
{
    public class GenericRepositry<TEntity>(ApplicationDbContext dbContext) : IGenericRepositry<TEntity> where TEntity : BaseClass
    {
        private readonly ApplicationDbContext _dbContext = dbContext;

        ////CRUD Operations

        //1.Get All 
        public IEnumerable<TEntity> GetAll(bool WithTracking = false)
        {
            if (WithTracking)

                return _dbContext.Set<TEntity>().Where(E=>E.IsDeleted !=true).ToList();
            else
                return _dbContext.Set<TEntity>().AsNoTracking().ToList();

        }
        //2. Get ById 
        public TEntity? GetById(int id)
        {
            var department = dbContext.Set<TEntity>().Find(id);
            return department;
        }
        //or 
        /// <summary>
        /// public Department? GetById(int id) => _dbContext.Departments.Find(id);
        /// </summary>

        //3.Update
        public int Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity); 
            int result = _dbContext.SaveChanges();
            return result;

        }

        //4.Delete
        public int Remove(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            int result = _dbContext.SaveChanges();
            return result;

        }

        //5.Insert(Add)
        public int Add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
            int result = _dbContext.SaveChanges();
            return result;
        }

        public IEnumerable<TResult> GetAll<TResult>(System.Linq.Expressions.Expression<Func<TEntity, TResult>> Selector)
        {
            return _dbContext.Set<TEntity>().Where(E=>E.IsDeleted !=true)
                .Select(Selector).ToList();
        }
    }
}


using Microsoft.EntityFrameworkCore;
using Model.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.ServiceModels
{
    public class ProductServiceModel
    {
        #region [- CRUD -]
        //Select ==> ok
        //Insert
        //Update
        //Delete 
        #endregion

        #region [- SelectAll() -]
        public List<Product> SelectAll()
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    var p = context.Product.ToList();
                    return p;
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion

        #region [- Insert() -]
        public void Insert(Product product)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Add(product);
                    context.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion

        #region [- Update() -]
        public void Update(Product product)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Update(product);
                    context.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion

        #region [- Delete() -]
        public void Delete(Product product)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Remove(product);
                    context.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion
        #region [- ResetCounter() -]
        public void ResetCounter()
        {
            using (var context = new FinalProjectDbContext())
            {
            context.Database.ExecuteSqlRaw(@"
            DELETE FROM Product;
            DBCC CHECKIDENT ('Product', RESEED, 0);");
            }
        }
        #endregion
    }
}

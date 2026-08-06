using Microsoft.EntityFrameworkCore;
using Model.DomainModels;
using Microsoft.EntityFrameworkCore;


namespace Model.ServiceModels
{
    public class PersonServiceModel
    {

        #region [- CRUD -]
        //Select ==> ok
        //Insert
        //Update
        //Delete 
        #endregion

        #region [- SelectAll() -]
        public List<Person> SelectAll()
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    var p = context.Person.ToList();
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
        public void Insert(Person person)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Add(person);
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
        public void Update(Person person)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Update(person);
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
        public void Delete(Person person)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Remove(person);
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
            DELETE FROM Person;
            DBCC CHECKIDENT ('Person', RESEED, 0);");
            }
        } 
        #endregion
    }
}

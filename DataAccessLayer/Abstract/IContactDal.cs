using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IContactDal:IRepository<Contact>
    {
        //CRUD
        //Type Name();
        List<Contact> List();

        void Insert(Contact p);

        void Update(Contact p);

        void Delete(Contact p);
    }
}


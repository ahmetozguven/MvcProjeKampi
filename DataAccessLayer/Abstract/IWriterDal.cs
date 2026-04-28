using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IWriterDal:IRepository<Writer>
    {
        //CRUD
        //Type Name();
        List<Writer> List();

        void Insert(Writer p);

        void Update(Writer p);

        void Delete(Writer p);

    }
}

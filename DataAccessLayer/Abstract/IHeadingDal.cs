using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IHeadingDal:IRepository<Heading>
    {
        //CRUD
        //Type Name();
        List<Heading> List();

        void Insert(Heading p);

        void Update(Heading p);

        void Delete(Heading p);

    }
}

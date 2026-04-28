using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IContentDal:IRepository<Content>
    {
        //CRUD
        //Type Name();
        List<Content> List();

        void Insert(Content p);

        void Update(Content p);

        void Delete(Content p);
    }
}

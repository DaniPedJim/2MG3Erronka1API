using ErronkaAPI.Modeloak;
using NHibernate.Linq;

namespace ErronkaAPI.Repositorioak
{
    public class MahaiaRepository
    {
        public List<Mahaia> Zerrenda()
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Mahaia>().OrderBy(m => m.Id).ToList();
            }
        }
    }
}

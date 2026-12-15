using ErronkaAPI.DTO;
using ErronkaAPI.Modeloak;
using NHibernate;
using NHibernate.Linq;

namespace ErronkaAPI.Repositorioak
{
    public class ErabiltzaileaRepository
    {
        public Erabiltzailea Lortu(string pass)
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Erabiltzailea>().Fetch(e => e.Komanda).FirstOrDefault(e => e.Pasahitza.Equals(pass));
            }
        }

        public IList<Erabiltzailea> GuztiakLortu()
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Erabiltzailea>().ToList();
            }
        }
    }
}

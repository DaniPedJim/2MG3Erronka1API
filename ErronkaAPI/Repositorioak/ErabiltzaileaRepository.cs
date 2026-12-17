using ErronkaAPI.DTO;
using ErronkaAPI.Modeloak;
using NHibernate;
using NHibernate.Linq;

namespace ErronkaAPI.Repositorioak
{
    public class ErabiltzaileaRepository
    {
        public IList<Erabiltzailea> GuztiakLortu()
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Erabiltzailea>().ToList();
            }
        }
        public bool Ezabatu(int id)
        {
            using (var session = NHibernateHelper.OpenSession())
            using (var trans = session.BeginTransaction())
            {
                Erabiltzailea era = session.Get<Erabiltzailea>(id);
                if (era == null) return false;
                session.Delete(era);
                trans.Commit();
                return true;
            }
        }
        public bool Eguneratu(Erabiltzailea era)
        {
            using (var session = NHibernateHelper.OpenSession())
            using (var trans = session.BeginTransaction())
            {
                session.Update(era);
                trans.Commit();
                return true;
            }
        }
        public Erabiltzailea Lortu(int id)
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Get<Erabiltzailea>(id);
            }
        }
        public Erabiltzailea Sortu(Erabiltzailea era)
        {
            using (var session = NHibernateHelper.OpenSession())
            using (var trans = session.BeginTransaction())
            {
                era.Pasahitza = BCrypt.Net.BCrypt.HashPassword(era.Pasahitza);
                session.Save(era);
                trans.Commit();
            }
            return era;
        }
    }
}

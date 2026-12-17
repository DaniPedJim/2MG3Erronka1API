using ErronkaAPI.Modeloak;


namespace ErronkaAPI.Repositorioak
{
    public class MahaiakRepository
    {
        public IList<Mahaia> GuztiakLortu()
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Mahaia>()
                              .OrderBy(m => m.Id)
                              .ToList();
            }
        }
    }
}

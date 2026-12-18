using ErronkaAPI.DTO;
using ErronkaAPI.Modeloak;
using NHibernate;

namespace ErronkaAPI.Repositorioak
{
    public class KomandaRepository
    {
        public Komanda? Sortu(KomandaDTO dto)
        {
            using (var session = NHibernateHelper.OpenSession())
            using (var trans = session.BeginTransaction())
            {
                var mahaia = session.Get<Mahaia>(dto.MahaiaId);
                var erabiltzailea = session.Get<Erabiltzailea>(dto.ErabiltzaileaId);

                if (mahaia == null || erabiltzailea == null) return null;
                if (mahaia.Egoera?.ToLower() != "libre") return null;

                var komanda = new Komanda
                {
                    Bezero_kop = dto.Bezero_kop,
                    Ordua = TimeOnly.FromDateTime(DateTime.Now),
                    Pagu_totala = 0,
                    Mahaia = mahaia,
                    Erabiltzailea = erabiltzailea
                };

                mahaia.Egoera = "okupatuta";

                session.Save(komanda);
                trans.Commit();
                return komanda;
            }
        }
    }
}
using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class ErabiltzaileaMap: ClassMap<Erabiltzailea>
    {
        public ErabiltzaileaMap()
        {
            Table("erabiltzaileak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();

            Map(x => x.Izena).Column("izena").Length(50).Not.Nullable();
            Map(x => x.Pasahitza).Column("pasahitza").Length(50).Not.Nullable();
            Map(x => x.Rol).Column("rol").Length(50).Not.Nullable();

            HasMany(x => x.Komanda).KeyColumn("erabiltzailea_id").Inverse().Cascade.AllDeleteOrphan().ExtraLazyLoad();
        }
    }
}

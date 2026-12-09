using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class KomandaMap : ClassMap<Komanda>
    {
        public KomandaMap()
        {
            Table("komandak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();

            

            References(x => x.Erabiltzailea).Column("erabiltzailea_id").Not.Nullable();
        }
    }
}

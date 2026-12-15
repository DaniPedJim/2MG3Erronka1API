using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class ErreserbaMap : ClassMap<Erreserba>
    {
        public ErreserbaMap()
        {
            Table("erreserbak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Bezero_izena).Column("bezero_izena").Length(50).Not.Nullable();
            Map(x => x.Bezero_abizena).Column("bezero_abizena").Length(50).Not.Nullable();
            Map(x => x.Telefonoa).Column("telefonoa").Not.Nullable();
            Map(x => x.Data).Column("erreserba_data").Not.Nullable();
            Map(x => x.pertsona_kop).Column("pertsona_kopurua").Not.Nullable();
            Map(x => x.egoera).Column("egoera").Length(20).Not.Nullable();

            References(x => x.Mahaia).Column("mahaia_id").Not.Nullable();
        }
    }
}
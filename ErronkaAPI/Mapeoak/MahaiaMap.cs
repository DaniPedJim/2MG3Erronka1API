using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class MahaiaMap : ClassMap<Mahaia>
    {
        public MahaiaMap()
        {
            Table("mahaiak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Kapazitate_max).Column("kapazitate_max").Not.Nullable();
            Map(x => x.Egoera).Column("egoera").Length(20).Not.Nullable();

            HasMany(x => x.Erreserba).KeyColumn("mahaia_id").Inverse().Cascade.AllDeleteOrphan().ExtraLazyLoad();
            HasMany(x => x.Komanda).KeyColumn("mahaia_id").Inverse().Cascade.AllDeleteOrphan().ExtraLazyLoad();
        }
    }
}
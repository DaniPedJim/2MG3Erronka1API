using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;
namespace ErronkaAPI.Mapeoak
{
    public class OsagaiaMap : ClassMap<Osagaia>
    {
        public OsagaiaMap()
        {
            Table("Osagaiak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();  
            Map(x => x.Izena).Column("izena").Length(100).Not.Nullable();
            Map(x => x.Stock_kop).Column("stock_kop").Not.Nullable();
            Map(x => x.Neurri_unitatea).Column("neurri_unitatea").Length(20).Not.Nullable();
            Map(x => x.Stock_min).Column("stock_min").Not.Nullable();
            HasMany(x => x.Hondakina).KeyColumn("osagaia_id").Inverse().Cascade.AllDeleteOrphan();
            HasMany(x => x.PlateraOsagaiak).KeyColumn("osagaia_id").Inverse().Cascade.AllDeleteOrphan();
        }
    }
}

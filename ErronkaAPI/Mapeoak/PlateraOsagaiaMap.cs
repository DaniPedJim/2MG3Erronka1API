using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class PlateraOsagaiaMap : ClassMap<PlateraOsagaia>
    {
        public PlateraOsagaiaMap()
        {
            Table("platera_osagaiak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Beharrezko_kantitatea).Column("beharrezko_kantitatea").Not.Nullable();

            References(x => x.Platera).Column("platera_id").Not.Nullable();
            References(x => x.Osagaia).Column("osagaia_id").Not.Nullable();
        }
    }
}
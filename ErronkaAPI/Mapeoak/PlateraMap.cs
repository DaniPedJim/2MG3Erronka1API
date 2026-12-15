using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class PlateraMap : ClassMap<Platera>
    {
        public PlateraMap()
        {
            Table("platerak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Izena).Column("izena").Length(100).Not.Nullable();
            Map(x => x.Deskribapena).Column("deskribapena").Length(255);
            Map(x => x.Prezioa).Column("prezioa").Precision(10).Scale(2).Not.Nullable();
            Map(x => x.Kategoria).Column("kategoria").Length(50).Not.Nullable();
            Map(x => x.Aktiboa).Column("aktiboa").Not.Nullable();

            HasMany(x => x.KomandaPlaterak).KeyColumn("platera_id").Inverse().Cascade.AllDeleteOrphan();
            HasMany(x => x.PlateraOsagaiak).KeyColumn("platera_id").Inverse().Cascade.AllDeleteOrphan();
        }
    }
}
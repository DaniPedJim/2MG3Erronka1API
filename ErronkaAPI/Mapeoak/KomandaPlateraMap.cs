using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class KomandaPlateraMap : ClassMap<KomandaPlatera>
    {
        public KomandaPlateraMap()
        {
            Table("komanda_platerak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Kantitatea).Column("kantitatea").Not.Nullable();
            Map(x => x.Prezioa).Column("prezioa").Precision(10).Scale(2).Not.Nullable();
            Map(x => x.Oharra).Column("oharra").Length(255);
            Map(x => x.Sukalde_egoera).Column("sukalde_egoera").Length(20).Not.Nullable();

            References(x => x.Komanda).Column("komanda_id").Not.Nullable();
            References(x => x.Platera).Column("platera_id").Not.Nullable();
        }
    }
}   
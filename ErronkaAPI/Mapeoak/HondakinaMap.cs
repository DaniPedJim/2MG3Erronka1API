using ErronkaAPI.Modeloak;
using FluentNHibernate.Mapping;

namespace ErronkaAPI.Mapeoak
{
    public class HondakinaMap : ClassMap<Hondakina>
    {
        public HondakinaMap()
        {
            Table("hondakinak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Kantitatea).Column("kantitatea").Not.Nullable();
            Map(x => x.Arrazoia).Column("arrazoia").Length(200).Not.Nullable();
            Map(x => x.Data).Column("data").Not.Nullable();
            References(x => x.Osagaia).Column("osagaia_id").Not.Nullable();
        }
    }
}

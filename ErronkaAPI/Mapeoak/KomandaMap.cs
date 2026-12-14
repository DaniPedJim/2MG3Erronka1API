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
            Map(x => x.Bezero_kop).Column("bezero_kop").Not.Nullable();
            Map(x => x.Ordua).Column("komanda_ordua").Not.Nullable();
            Map(x => x.Egoera).Column("egoera").Length(20).Not.Nullable();
            Map(x => x.Ordainketa_mota).Column("ordainketa_mota").Length(50);
            Map(x => x.Pagu_totala).Column("pagu_totala").Precision(10).Scale(2).Not.Nullable();

            References(x => x.Erabiltzailea).Column("erabiltzailea_id").Not.Nullable();
            References(x => x.Mahaia).Column("mahaia_id").Not.Nullable();

            HasMany(x => x.KomandaPlaterak).KeyColumn("komanda_id").Inverse().Cascade.AllDeleteOrphan();
        }
    }
}
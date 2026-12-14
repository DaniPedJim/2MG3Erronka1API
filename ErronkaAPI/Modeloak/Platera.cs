namespace ErronkaAPI.Modeloak
{
    public class Platera
    {
        public virtual int Id { get; set; }
        public virtual string Izena { get; set; }
        public virtual string Deskribapena { get; set; }
        public virtual Decimal Prezioa { get; set; }
        public virtual string Kategoria { get; set; }
        public virtual bool Aktiboa { get; set; }

        public virtual IList<KomandaPlatera> KomandaPlaterak { get; set; } = new List<KomandaPlatera>();
        public virtual IList<PlateraOsagaia> PlateraOsagaiak { get; set; } = new List<PlateraOsagaia>();
    }
}
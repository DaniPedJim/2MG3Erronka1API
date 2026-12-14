namespace ErronkaAPI.Modeloak
{
    public class KomandaPlatera
    {
        public virtual int Id { get; set; }
        public virtual int Kantitatea { get; set; }
        public virtual Decimal Prezioa { get; set; }
        public virtual string Oharra { get; set; }
        public virtual string Sukalde_egoera { get; set; } = "zain";

        public virtual Komanda Komanda { get; set; }
        public virtual Platera Platera { get; set; }
    }
}

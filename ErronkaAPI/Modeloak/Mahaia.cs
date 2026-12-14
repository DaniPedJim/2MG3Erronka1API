namespace ErronkaAPI.Modeloak
{
    public class Mahaia
    {
        public virtual int Id { get; set; }
        public virtual int Kapazitate_max { get; set; }
        public virtual string Egoera { get; set; } = "libre";

        public virtual IList<Erreserba> Erreserba { get; set; } = new List<Erreserba>();
        public virtual void ErreserbaGehitu(Erreserba e)
        {
            e.Mahaia = this;
            Erreserba.Add(e);
        }
        public virtual IList<Komanda> Komanda { get; set; } = new List<Komanda>();
        public virtual void KomandaGehitu(Komanda k)
        {
            k.Mahaia = this;
            Komanda.Add(k);
        }
    }
}

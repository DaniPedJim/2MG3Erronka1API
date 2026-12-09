namespace ErronkaAPI.Modeloak
{
    public class Komanda
    {
        public virtual int Id { get; set; }
        public virtual int Bezero_kop { get; set; }
        public virtual TimeOnly Ordua { get; set; }
        public virtual bool Egoera { get; set; }
        public virtual string Ordainketa_mota { get; set; }
        public virtual Decimal Pagu_totala { get; set; }

        public virtual Erabiltzailea Erabiltzailea { get; set; }
        public virtual Mahaia Mahaia { get; set; }
        public virtual IList<Platera> Platera { get; set; } = new List<Platera>();
        public virtual void PlateraGehitu(Platera p)
        {
            Platera.Add(p);
            p.Komanda.Add(this);
        }
        public virtual void PlateraKendu(Platera p)
        {
            Platera.Remove(p);
            p.Komanda.Remove(this);
        }
    }
}

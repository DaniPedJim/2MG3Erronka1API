namespace ErronkaAPI.Modeloak
{
    public class Komanda
    {
        public virtual int Id { get; set; }
        public virtual int Bezero_kop { get; set; }
        public virtual TimeOnly Ordua { get; set; }
        public virtual string Egoera { get; set; } = "irekita";
        public virtual string Ordainketa_mota { get; set; }
        public virtual Decimal Pagu_totala { get; set; }

        public virtual Erabiltzailea Erabiltzailea { get; set; }
        public virtual Mahaia Mahaia { get; set; }

        public virtual IList<KomandaPlatera> KomandaPlaterak { get; set; } = new List<KomandaPlatera>();
        public virtual void PlateraGehitu(Platera p, int kantitatea, string oharra = null)
        {
            KomandaPlaterak.Add(new KomandaPlatera
            {
                Komanda = this,
                Platera = p,
                Kantitatea = kantitatea,
                Prezioa = p.Prezioa,
                Oharra = oharra
            });
        }
        public virtual void PlateraKendu(KomandaPlatera kp)
        {
            KomandaPlaterak.Remove(kp);
        }
    }
}
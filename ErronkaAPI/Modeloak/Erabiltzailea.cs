namespace ErronkaAPI.Modeloak
{
    public class Erabiltzailea
    {
        public virtual int Id { get; set; }
        public virtual string Izena { get; set; }
        public virtual string Pasahitza { get; set; }
        public virtual string Rol { get; set; }

        public virtual IList<Komanda> Komanda { get; set; } = new List<Komanda>();
        public virtual void KomandaGehitu(Komanda k)
        {
            k.Erabiltzailea = this;
            Komanda.Add(k);
        }
    }
}

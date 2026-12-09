namespace ErronkaAPI.Modeloak
{
    public class Erreserba
    {
        public virtual int Id { get; set; }
        public virtual string Bezero_izena { get; set; }
        public virtual string Bezero_abizena { get; set; }
        public virtual int Telefonoa { get; set; }
        public virtual DateTime Data { get; set; }
        public virtual int pertsona_kop { get; set; }
        public virtual bool egoera { get; set; }

        public virtual Mahaia Mahaia { get; set; }
    }
}

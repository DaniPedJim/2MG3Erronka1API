namespace ErronkaAPI.Modeloak
{
    public class Osagaia
    {
        public virtual int Id { get; set; }
        public virtual string Izena { get; set; }
        public virtual int Stock_kop { get; set; }
        public virtual string Neurri_unitatea { get; set; }
        public virtual int Stock_min { get; set; }

        public virtual IList<PlateraOsagaia> PlateraOsagaiak { get; set; } = new List<PlateraOsagaia>();

        public virtual IList<Hondakina> Hondakina { get; set; } = new List<Hondakina>();
        public virtual void HondakinaGehitu(Hondakina h)
        {
            h.Osagaia = this;
            Hondakina.Add(h);
        }
    }
}
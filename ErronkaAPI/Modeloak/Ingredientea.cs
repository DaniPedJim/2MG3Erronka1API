namespace ErronkaAPI.Modeloak
{
    public class Ingredientea
    {
        public virtual int Id { get; set; }
        public virtual string Izena { get; set; }
        public virtual int Stock_kop { get; set; }
        public virtual string Neurri_unitatea { get; set; }
        public virtual int Stock_min { get; set; }

        public virtual IList<Platera> Platera { get; set; } = new List<Platera>();
        public virtual void PlateraGehitu(Platera p)
        {
            p.Ingredientea.Add(this);
            Platera.Add(p);
        }
        public virtual void PlateraKendu(Platera p)
        {
            p.Ingredientea.Remove(this);
            Platera.Remove(p);
        }
        public virtual IList<Hondakina> Hondakina { get; set; } = new List<Hondakina>();
        public virtual void HondakinaGehitu(Hondakina h)
        {
            h.Ingredientea = this;
            Hondakina.Add(h);
        }
    }
}

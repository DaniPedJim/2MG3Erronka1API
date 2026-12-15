namespace ErronkaAPI.Modeloak
{
    public class PlateraOsagaia
    {
        public virtual int Id { get; set; }
        public virtual int Beharrezko_kantitatea { get; set; }

        public virtual Platera Platera { get; set; }
        public virtual Osagaia Osagaia { get; set; }
    }
}
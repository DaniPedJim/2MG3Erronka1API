namespace ErronkaAPI.Modeloak
{
    public class Hondakina
    {
        public virtual int Id { get; set; }
        public virtual int Kantitatea { get; set; }
        public virtual string Arrazoia { get; set; }
        public virtual DateOnly Data { get; set; }

        public virtual Ingredientea Ingredientea { get; set; }
    }
}

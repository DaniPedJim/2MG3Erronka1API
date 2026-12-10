using ErronkaAPI.Modeloak;

namespace ErronkaAPI.DTO
{
    public class Bihurketak
    {
        public static ErabiltzaileaDTO? ErabiltzaileaDTOra(Erabiltzailea e) => (e==null) ? null : new ErabiltzaileaDTO
        {
            Id = e.Id,
            Izena = e.Izena,
            Pasahitza = e.Pasahitza,
            Rol = e.Rol,
            Komandak = e.Komanda.Select(x => KomandaDTOra(x)).ToList()
        };
        public static KomandaDTO KomandaDTOra(Komanda k) => new KomandaDTO
        {
            Id = k.Id
        };

        public static Erabiltzailea ErabiltzaileaModelora(ErabiltzaileaDTO d)
        {
            var e = new Erabiltzailea
            {
                Id = d.Id,
                Izena = d.Izena,
                Pasahitza = d.Pasahitza,
                Rol = d.Rol
            };
            foreach (var komanda in d.Komandak)
            {
                e.KomandaGehitu(KomandaModelora(komanda));
            }
            return e;
        }
        public static Komanda KomandaModelora(KomandaDTO d) => new Komanda
        {
            Id = d.Id
        };
        public static IngredienteaDTO? IngredienteaDTOra(Ingredientea i) => (i == null) ? null : new IngredienteaDTO
        {
            Id = i.Id,
            Izena = i.Izena,
            Stock_kop = i.Stock_kop,
            Neurri_unitatea = i.Neurri_unitatea,
            Stock_min = i.Stock_min,
        };
        public static Ingredientea IngredienteaModelora(IngredienteaDTO d) => new Ingredientea
        {
            Id = d.Id,
            Izena = d.Izena,
            Stock_kop = d.Stock_kop,
            Neurri_unitatea = d.Neurri_unitatea,
            Stock_min = d.Stock_min,


        };
    }
}

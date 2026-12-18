using ErronkaAPI.Modeloak;

namespace ErronkaAPI.DTO
{
    public class Bihurketak
    {
        public static ErabiltzaileaDTO? ErabiltzaileaDTOra(Erabiltzailea e) => (e==null) ? null : new ErabiltzaileaDTO
        {
            Id = e.Id,
            Izena = e.Izena,
            Rol = e.Rol
        };
        public static KomandaDTO KomandaDTOra(Komanda k) => new KomandaDTO
        {
            Id = k.Id,
            Bezero_kop = k.Bezero_kop,
            MahaiaId = k.Mahaia.Id, 
            ErabiltzaileaId = k.Erabiltzailea.Id,
            Egoera = k.Egoera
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
        public static MahaiaDTO? MahaiaDTOra(Mahaia m) => (m == null) ? null : new MahaiaDTO
        {
            Id = m.Id,
            Kapazitate_max = m.Kapazitate_max,
            Egoera = m.Egoera
        };
        public static OsagaiaDTO? OsagaiakDTOra(Osagaia i) => (i == null) ? null : new OsagaiaDTO
        {
            Id = i.Id,
            Izena = i.Izena,
            Stock_kop = i.Stock_kop,
            Neurri_unitatea = i.Neurri_unitatea,
            Stock_min = i.Stock_min,
        };
        public static Osagaia OsagaiakModelora(OsagaiaDTO d) => new Osagaia
        {
            Id = d.Id,
            Izena = d.Izena,
            Stock_kop = d.Stock_kop,
            Neurri_unitatea = d.Neurri_unitatea,
            Stock_min = d.Stock_min,


        };
        public static HondakinaDTO? HondakinaDTOra(Hondakina h) => (h == null) ? null : new HondakinaDTO
        {
            Id =h.Id,
            Kantitatea = h.Kantitatea,
            Arrazoia = h.Arrazoia,
            Data = h.Data,
            OsagaiaId = h.Osagaia.Id,
            OsagaiaIzena = h.Osagaia.Izena
        };
        public static Hondakina HondakinaModeloa(HondakinaDTO d) => new Hondakina
        {
            Id = d.Id,
            Kantitatea = d.Kantitatea,
            Arrazoia = d.Arrazoia,
            Data = d.Data
        };
    }
}

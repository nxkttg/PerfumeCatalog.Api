using Domain.Notes;
using Domain.Perfumes;
using Domain.Photos;

namespace Tests.Data;

public static class PerfumesData
{
    public static Perfume BaccaratRouge() => Perfume.New(
        PerfumeId.New(),
        "Baccarat Rouge 540",
        "Amber floral fragrance with saffron and jasmine.",
        PerfumeDetails.New("EDP", 70, 2015, "Long-lasting"));

    public static Perfume BlackOpium() => Perfume.New(
        PerfumeId.New(),
        "Black Opium",
        "Sweet gourmand fragrance with coffee and vanilla.",
        PerfumeDetails.New("EDP", 50, 2014, "Moderate"));

    public static PerfumeNote Link(Perfume perfume, Note note) => PerfumeNote.New(perfume.Id, note.Id);

    public static Photo Photo(Perfume perfume) => Domain.Photos.Photo.New(PhotoId.New(), "bottle.png", perfume.Id);
}

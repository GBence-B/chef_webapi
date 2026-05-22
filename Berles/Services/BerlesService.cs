using ChefRentalApi.Berles.Domain;
using ChefRentalApi.Berles.Persistence;
using Microsoft.EntityFrameworkCore;


namespace ChefRentalApi.Berles.Services;


public class BerlesService

{
    private readonly ChefRentalDbContext _db;

    public BerlesService(ChefRentalDbContext db)
    {
        _db = db;
    }

    public async Task<List<Berles.Domain.Berles>> GetAllAsync(CancellationToken ct)
        => await _db.Berlesek.AsNoTracking().ToListAsync(ct);

    public async Task<Berles.Domain.Berles?> GetByIdAsync(int id, CancellationToken ct)
        => await _db.Berlesek.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);


    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await _db.Berlesek.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return false;
        _db.Berlesek.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<(bool ok, string? error, ChefRentalApi.Berles.Domain.Berles? created)> CreateAsync(

        int uid,
        int chefId,
        DateTime startDate,
        DateTime endDate,
        int dailyRate,
        int baseFee,
        CancellationToken ct)
    {
        var start = startDate.Date;
        var end = endDate.Date;

        // 1. Start >= holnapi nap
        // A feladat szövegéből: "holnapi nap" => a holnapi dátum (helyi/UTC elég), időrészt elhagyjuk.
        var tomorrow = DateTime.Today.AddDays(1);
        if (start < tomorrow)
            return (false, "A bérlés kezdőnapja nem lehet korábbi, mint a holnapi nap.", null);


        // 2-3. időtartam 3..14 nap (inclusive)
        if (end < start)
            return (false, "EndDate nem lehet korábbi, mint a StartDate.", null);

        var days = (end - start).TotalDays + 1;
        var intDays = (int)days;
        if (intDays < 3)
            return (false, "A bérlés időtartama legalább 3 nap kell legyen.", null);
        if (intDays > 14)
            return (false, "A bérlés időtartama legfeljebb 14 nap lehet.", null);

        // 4. Nem lehet átfedés ugyanarra a chefId-ra
        // Átfedés, ha [start,end] metszi egy másik [s,e] intervallumot.
        var overlapExists = await _db.Berlesek.AnyAsync(
            x => x.ChefId == chefId &&
                 x.StartDate.Date <= end &&
                 x.EndDate.Date >= start,
            ct);

        if (overlapExists)
            return (false, "Ugyanarra a chefId-ra az adott időszakban nem lehet többször bérlést létrehozni.", null);

        var entity = new ChefRentalApi.Berles.Domain.Berles

        {
            Uid = uid,
            ChefId = chefId,
            StartDate = start,
            EndDate = end,
            DailyRate = dailyRate,
            BaseFee = baseFee
        };

        _db.Berlesek.Add(entity);
        await _db.SaveChangesAsync(ct);
        return (true, null, entity);
    }
}


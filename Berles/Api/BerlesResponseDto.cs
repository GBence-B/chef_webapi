using ChefRentalApi.Berles.Domain;

namespace ChefRentalApi.Berles.Api;

public class BerlesResponseDto
{
    public int Id { get; set; }
    public int Uid { get; set; }
    public int ChefId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DailyRate { get; set; }
    public int BaseFee { get; set; }
    public int TotalPrice { get; set; }

    public static BerlesResponseDto FromEntity(ChefRentalApi.Berles.Domain.Berles b) => new()

    {
        Id = b.Id,
        Uid = b.Uid,
        ChefId = b.ChefId,
        StartDate = b.StartDate,
        EndDate = b.EndDate,
        DailyRate = b.DailyRate,
        BaseFee = b.BaseFee,
        TotalPrice = b.TotalPrice
    };
}


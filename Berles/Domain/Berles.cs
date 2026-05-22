using System.ComponentModel.DataAnnotations.Schema;

namespace ChefRentalApi.Berles.Domain;

public class Berles
{
    public int Id { get; set; }
    public int Uid { get; set; }
    public int ChefId { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int DailyRate { get; set; }
    public int BaseFee { get; set; }

    [NotMapped]
    public int TotalPrice => CalculateTotalPrice();

    private int CalculateTotalPrice()
    {
        var days = (EndDate.Date - StartDate.Date).TotalDays;
        // Inclusive: 3 nap = Start..Start+2
        var billableDays = (int)Math.Round(days) + 1;
        if (billableDays < 0) billableDays = 0;
        return (billableDays * DailyRate) + BaseFee;
    }
}


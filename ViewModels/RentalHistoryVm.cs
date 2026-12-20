namespace TP2_EFCore.ViewModels;

public class RentalHistoryVm
{
    public int RentalId { get; set; }

    public string MovieName { get; set; } = string.Empty;

    public DateTime RentedAt { get; set; }
}
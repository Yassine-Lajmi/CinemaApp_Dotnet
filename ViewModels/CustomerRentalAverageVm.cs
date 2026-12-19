namespace TP2_EFCore.ViewModels;

public class CustomerRentalAverageVm
{
    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int RentalCount { get; set; }
}
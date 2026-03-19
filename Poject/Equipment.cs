namespace DefaultNamespace;

public class Equipment
{
    private static int _idCounter = 0; 

    public string UniqueID { get; private set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double RentalPricePerDay { get; set; }
    public bool Available { get; private set; }
    public double Deposit { get; set; }
    public string Brand { get; set; }

    public Equipment(string name, string category)
    {
        
    }
    
}
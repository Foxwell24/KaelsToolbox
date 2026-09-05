using PhoneInvoiceGen.Backend.Saving;
using SQLite;

namespace PhoneInvoiceGen.Backend;

public class Profile : DBSavedItem
{
    public static Profile Curent { get; private set; } = new();

    public static void SetCurent(Profile newProfile, bool changed = true)
    {
        if (changed) newProfile.Modified = DateTime.UtcNow;
        Curent = newProfile.Clone();
        LocalStorage.Instance.database.Update(newProfile);
    }

    public Profile Clone()
    {
        return new()
        {
            Name = Name,
            Company = Company,
            Email = Email,
            Mobile = Mobile,
            Street = Street,
            City = City,
            State = State,
            Postcode = Postcode,
            ABN = ABN,
            BSB = BSB,
            ACC = ACC,
            ACC_Name = ACC_Name,
            HasGST = HasGST,

            ID = ID,
            Created = Created,
            Modified = Modified,
            Deleted = Deleted
        };
    }

    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int Postcode { get; set; } = 0;
    public string ABN { get; set; } = string.Empty;

    public string BSB { get; set; } = string.Empty;
    public string ACC { get; set; } = string.Empty;
    public string ACC_Name { get; set; } = string.Empty;

    public bool HasGST { get; set; } = false;
}

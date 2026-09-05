using PhoneInvoiceGen.Backend.Saving;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneInvoiceGen.Backend;

public class Client : DBSavedItem
{
    private static List<Client> list = [];
    public static List<Client> List => [.. list];

    public static bool Add(string Name, string Company, string Email)
    {
        if (list.Find(x => x.Name == Name) is not null) return false;

        list.Insert(0, new Client { Name = Name, Company = Company, Email = Email });
        LocalStorage.Instance.database.Insert(list[0]);
        return true;
    }

    public static void Replace(List<Client> clients) => list = clients;

    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaelsToolBox_2.Database;

public interface IDatabase
{
    void Add(DatabaseItem Item);
    void Update(DatabaseItem Item);
    DatabaseItem? Get(string ID);
    List<DatabaseItem> GetAll(bool GetDeleted = false);

}

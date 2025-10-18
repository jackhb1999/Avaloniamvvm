using System.Collections.Generic;
using System.Threading.Tasks;
using Avaloniamvvm.Models;

namespace Avaloniamvvm.Services;

public interface IPoetryStorage
{
    Task CreateTableAsync();
    Task InsertAsync(Poetry poetry);

    // Task<IEnumerable<Poetry>> ListAsync();

    Task<IList<Poetry>> ListAsync();

    Task<IList<Poetry>> QueryAsync(string keyword);


}
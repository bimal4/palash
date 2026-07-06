using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Persistence.Dapper
{
    public interface IDapperHelper
    {
        Task<IEnumerable<T>> QueryAsync<T>(string sql,DynamicParameters parameters,CommandType commandType);

        Task<T> QueryFirstOrDefaultAsync<T>(string sql,DynamicParameters parameters,CommandType commandType);

        Task<int> ExecuteAsync(string sql, DynamicParameters parameters,CommandType commandType);
    }
}

using Dapper;
using PalashEnterprise.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Persistence.Dapper
{
    public class DapperHelper : IDapperHelper
    {
        private readonly DbContext _context;

        public DapperHelper(DbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql,DynamicParameters parameters,CommandType commandType)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<T>(sql,parameters,commandType: commandType);
        }

        public async Task<T> QueryFirstOrDefaultAsync<T>(string sql,DynamicParameters parameters,CommandType commandType)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<T>(sql,parameters,commandType: commandType);
        }

        public async Task<int> ExecuteAsync(string sql,DynamicParameters parameters,CommandType commandType)
        {
            using var connection = _context.CreateConnection();

            return await connection.ExecuteAsync(sql,parameters,commandType: commandType);
        }
    }
}

using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Threading.Tasks;
using Dapper;
using System.Linq;

namespace DataAccessLogic
{
    public class GenericDataAccess
    {
        private readonly string connectionstring;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="connectionstring"></param>
        public GenericDataAccess(string connectionstring)
        {
            this.connectionstring = connectionstring;
        }


        /// <summary>
        /// Executes resultset returning stored procedure with given arguments
        /// </summary>
        /// <param name="sprocName">sprocName">Name of stored procedure</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns></returns>
        public dynamic? ExecuteSprocQuery(string sprocName, IDictionary<string, object> parameters)
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = Connection.Connect(connectionstring);
            var retval = conn.Query<ExpandoObject>(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            return retval.SingleOrDefault();
        }


        /// <summary>
        ///  Executes multi-resultset returning stored procedure with given arguments
        /// </summary>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns></returns>
        public dynamic ExecuteSprocQuery(string sprocName, string[] multiResultsetNames, IDictionary<string, object> parameters)
        {
            dynamic retval = new ExpandoObject();
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = Connection.Connect(connectionstring);
            var reader = conn.QueryMultiple(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);

            if ((multiResultsetNames?.Length ?? 0) > 0)
            {
                foreach (var resultsetName in multiResultsetNames!)
                {
                    var resultset = reader.Read<ExpandoObject>();
                    ((IDictionary<string, object>)retval).Add(resultsetName, resultset);
                    if (reader.IsConsumed) break;
                }
            }
            return retval;
        }


        /// <summary>
        ///  Executes resultset returning stored procedure with given arguments
        /// </summary>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns></returns>
        public async Task<dynamic?> ExecuteSprocQueryAsync(string sprocName, IDictionary<string, object> parameters)
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = Connection.Connect(connectionstring);
            var retval = await conn.QueryAsync<ExpandoObject>(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            return retval.SingleOrDefault();
        }



        /// <summary>
        ///  Executes multi-resultset returning stored procedure with given arguments
        /// </summary>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="multiResultsetNames">Names assigned to resultsets</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns></returns>
        public async Task<dynamic> ExecuteSprocQueryAsync(string sprocName, string[] multiResultsetNames, IDictionary<string, object> parameters)
        {
            dynamic retval = new ExpandoObject();
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);

            var reader = conn.QueryMultiple(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);

            if ((multiResultsetNames?.Length ?? 0) > 0)
            {
                foreach (var resultsetName in multiResultsetNames!)
                {
                    var resultset = reader.Read<ExpandoObject>();
                    ((IDictionary<string, object>)retval).Add(resultsetName, resultset);
                    if (reader.IsConsumed) break;
                }
            }
            return retval;
        }


        /// <summary>
        /// Executes resultset returning stored procedure with given arguments
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="cmdText">Name of stored procedure</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns>IEnumerable<TResult></returns>
        public List<TResult> ExecuteSprocQuery<TResult>(string sprocName, IDictionary<string, object> parameters) where TResult : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = Connection.Connect(connectionstring);
            var retval = conn.Query<TResult>(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            return retval.ToList();
        }

        public List<TResult> ExecuteSprocQuery<TResult>(string sprocName) where TResult : new()
        {

            using var conn = Connection.Connect(connectionstring);
            var retval = conn.Query<TResult>(sql: sprocName, commandType: CommandType.StoredProcedure);
            return retval.ToList();
        }

        /// <summary>
        /// Asynchronously Executes resultset returning stored procedure with given arguments
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns></returns>
        public async Task<List<TResult>> ExecuteSprocQueryAsync<TResult>(string sprocName, IDictionary<string, object> parameters) where TResult : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var retval = await conn.QueryAsync<TResult>(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            return retval.ToList();
        }

        /// <summary>
        /// Asynchronously Executes resultset returning stored procedure with given arguments
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <returns></returns>
        public async Task<List<TResult>> ExecuteSprocQueryAsync<TResult>(string sprocName) where TResult : new()
        {
            using var conn = await Connection.ConnectAsync(connectionstring);
            var retval = await conn.QueryAsync<TResult>(sql: sprocName, commandType: CommandType.StoredProcedure);
            return retval.ToList();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<TResult> ExecuteSprocQuerySingleAsync<TResult>(string sprocName, IDictionary<string, object> parameters) where TResult : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var retval = await conn.QueryFirstAsync<TResult>(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            return retval;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="parameters"></param>
        /// <param name="outParameter"></param>
        /// <returns></returns>
        public async Task<(TResult ResultSet, TOutput OutPutParameter)> ExecuteSprocQuerySingleAsync<TResult, TOutput>(string sprocName, IDictionary<string, object> parameters, string outParameter) where TResult : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var retval = await conn.QueryFirstAsync<TResult>(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            TOutput outParam = dynamicParameters.Get<TOutput>(outParameter);
            return (retval, outParam);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TOutput"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="parameters"></param>
        /// <param name="outParameter"></param>
        /// <returns></returns>
        public async Task<(List<dynamic> ResultSet, TOutput OutPutParameter)> ExecuteSprocQueryAsync<TOutput>(string sprocName, IDictionary<string, object> parameters, string outParameter)
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters, outParameter);
            using var conn = Connection.Connect(connectionstring);
            var retval = await conn.QueryAsync<dynamic>(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            TOutput outParam = dynamicParameters.Get<TOutput>(outParameter);
            return (retval.ToList(), outParam);
        }


        /// <summary>
        ///  Executes multi-resultset returning stored procedure with given arguments
        /// </summary>
        /// <typeparam name="TResultset">Type of Aggregate Results</typeparam>
        /// <typeparam name="TResult1">Type of first Resultset</typeparam>
        /// <typeparam name="TResult2">Type of Second resultset</typeparam>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="resultAggregator">Resultset Aggregate</param>
        /// <param name="parameters">>Stored Procedure Parameters</param>
        /// <returns></returns>
        public TResultset ExecuteSprocQuery<TResultset, TResult1, TResult2>(string sprocName, Func<List<TResult1>, List<TResult2>, TResultset> resultAggregator,
            IDictionary<string, object> parameters) where TResultset : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = Connection.Connect(connectionstring);
            var reader = conn.QueryMultiple(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            var retval1 = reader.Read<TResult1>();
            var retval2 = reader.Read<TResult2>();
            return resultAggregator(retval1.ToList(), retval2.ToList());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="parameters"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1>(string sprocName, IDictionary<string, object> parameters,
            Func<List<TResult1>, TResultset> resultAggregator) where TResultset : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            var retval1 = await reader.ReadAsync<TResult1>();
            return resultAggregator(retval1.ToList());
        }

        
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1>(string sprocName,
            Func<List<TResult1>, TResultset> resultAggregator) where TResultset : new()
        {
            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            return resultAggregator(retval1.ToList());
        }

        /// <summary>
        /// Asynchronously Executes multi-resultset returning stored procedure
        /// </summary>
        /// <typeparam name="TResultset">Type of aggregate resultset</typeparam>
        /// <typeparam name="TResult1">Type of first resultset</typeparam>
        /// <typeparam name="TResult2">Type of second resultset</typeparam>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="resultAggregator">Resultset Aggregate</param>
        /// <param name="parameters">>Stored Procedure Parameters</param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2>(string sprocName, IDictionary<string, object> parameters,
            Func<List<TResult1>, List<TResult2>, TResultset> resultAggregator
            ) where TResultset : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            return resultAggregator(retval1.ToList(), retval2.ToList());
        }

        /// <summary>
        /// Asynchronously Executes multi-resultset returning stored procedure
        /// </summary>
        /// <typeparam name="TResultset">Type of aggregate resultset</typeparam>
        /// <typeparam name="TResult1">Type of first resultset</typeparam>
        /// <typeparam name="TResult2">Type of second resultset</typeparam>
        /// <typeparam name="TResult3">Type of third resultset</typeparam>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="resultAggregator">Resultset Aggregate</param>
        /// <param name="parameters">>Stored Procedure Parameters</param>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3>(string sprocName, IDictionary<string, object> parameters,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, TResultset> resultAggregator
            ) where TResultset : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList());
        }

        /// <summary>
        /// Asynchronously Executes multi-resultset returning stored procedure
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="parameters"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4>(string sprocName, IDictionary<string, object> parameters,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, TResultset> resultAggregator
            ) where TResultset : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList());
        }

        /// <summary>
        /// Asynchronously Executes multi-resultset returning stored procedure
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <typeparam name="TResult5"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="parameters"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4, TResult5>(string sprocName, IDictionary<string, object> parameters,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, List<TResult5>, TResultset> resultAggregator
            ) where TResultset : new()
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            var retval5 = await reader.ReadAsync<TResult5>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList(), retval5.ToList());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <typeparam name="TResult5"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4, TResult5>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, List<TResult5>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            var retval5 = await reader.ReadAsync<TResult5>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList(), retval5.ToList());
        }


        /// <summary>
        /// Asynchronously Executes multi-resultset returning stored procedure
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <typeparam name="TResult5"></typeparam>
        /// <typeparam name="TResult6"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4, TResult5, TResult6>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, List<TResult5>, List<TResult6>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            var retval5 = await reader.ReadAsync<TResult5>();
            var retval6 = await reader.ReadAsync<TResult6>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList(), retval5.ToList(), retval6.ToList());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <typeparam name="TResult5"></typeparam>
        /// <typeparam name="TResult6"></typeparam>
        /// <typeparam name="TResult7"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4, TResult5, TResult6, TResult7>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, List<TResult5>, List<TResult6>, List<TResult7>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            var retval5 = await reader.ReadAsync<TResult5>();
            var retval6 = await reader.ReadAsync<TResult6>();
            var retval7 = await reader.ReadAsync<TResult7>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList(), retval5.ToList(), retval6.ToList(), retval7.ToList());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <typeparam name="TResult5"></typeparam>
        /// <typeparam name="TResult6"></typeparam>
        /// <typeparam name="TResult7"></typeparam>
        /// <typeparam name="TResult8"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4, TResult5, TResult6, TResult7, TResult8>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, List<TResult5>, List<TResult6>, List<TResult7>, List<TResult8>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            var retval5 = await reader.ReadAsync<TResult5>();
            var retval6 = await reader.ReadAsync<TResult6>();
            var retval7 = await reader.ReadAsync<TResult7>();
            var retval8 = await reader.ReadAsync<TResult8>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList(), retval5.ToList(), retval6.ToList(), retval7.ToList(), retval8.ToList());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <typeparam name="TResult5"></typeparam>
        /// <typeparam name="TResult6"></typeparam>
        /// <typeparam name="TResult7"></typeparam>
        /// <typeparam name="TResult8"></typeparam>
        /// <typeparam name="TResult9"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4, TResult5, TResult6, TResult7, TResult8, TResult9>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, List<TResult5>, List<TResult6>, List<TResult7>, List<TResult8>, List<TResult9>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            var retval5 = await reader.ReadAsync<TResult5>();
            var retval6 = await reader.ReadAsync<TResult6>();
            var retval7 = await reader.ReadAsync<TResult7>();
            var retval8 = await reader.ReadAsync<TResult8>();
            var retval9 = await reader.ReadAsync<TResult9>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList(), retval5.ToList(), retval6.ToList(), retval7.ToList(), retval8.ToList(), retval9.ToList());
        }

        /// <summary>
        /// /
        /// </summary>
        /// <typeparam name="TResultset"></typeparam>
        /// <typeparam name="TResult1"></typeparam>
        /// <typeparam name="TResult2"></typeparam>
        /// <typeparam name="TResult3"></typeparam>
        /// <typeparam name="TResult4"></typeparam>
        /// <typeparam name="TResult5"></typeparam>
        /// <typeparam name="TResult6"></typeparam>
        /// <typeparam name="TResult7"></typeparam>
        /// <typeparam name="TResult8"></typeparam>
        /// <typeparam name="TResult9"></typeparam>
        /// <typeparam name="TResult10"></typeparam>
        /// <param name="sprocName"></param>
        /// <param name="resultAggregator"></param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3, TResult4, TResult5, TResult6, TResult7, TResult8, TResult9, TResult10>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, List<TResult4>, List<TResult5>, List<TResult6>, List<TResult7>, List<TResult8>, List<TResult9>, List<TResult10>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            var retval4 = await reader.ReadAsync<TResult4>();
            var retval5 = await reader.ReadAsync<TResult5>();
            var retval6 = await reader.ReadAsync<TResult6>();
            var retval7 = await reader.ReadAsync<TResult7>();
            var retval8 = await reader.ReadAsync<TResult8>();
            var retval9 = await reader.ReadAsync<TResult9>();
            var retval10 = await reader.ReadAsync<TResult10>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList(), retval4.ToList(), retval5.ToList(), retval6.ToList(), retval7.ToList(), retval8.ToList(), retval9.ToList(), retval10.ToList());
        }


        /// <summary>
        /// Asynchronously Executes multi-resultset returning stored procedure
        /// </summary>
        /// <typeparam name="TResultset">Type of aggregate resultset</typeparam>
        /// <typeparam name="TResult1">Type of first resultset</typeparam>
        /// <typeparam name="TResult2">Type of second resultset</typeparam>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="resultAggregator">Resultset Aggregate</param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2>(string sprocName,
            Func<List<TResult1>, List<TResult2>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            return resultAggregator(retval1.ToList(), retval2.ToList());
        }

        /// <summary>
        /// Asynchronously Executes multi-resultset returning stored procedure
        /// </summary>
        /// <typeparam name="TResultset">Type of aggregate resultset</typeparam>
        /// <typeparam name="TResult1">Type of first resultset</typeparam>
        /// <typeparam name="TResult2">Type of second resultset</typeparam>
        /// <typeparam name="TResult3">Type of second resultset</typeparam>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="resultAggregator">Resultset Aggregate</param>
        /// <returns></returns>
        public async Task<TResultset> ExecuteSprocQueryAsync<TResultset, TResult1, TResult2, TResult3>(string sprocName,
            Func<List<TResult1>, List<TResult2>, List<TResult3>, TResultset> resultAggregator
            ) where TResultset : new()
        {

            using var conn = await Connection.ConnectAsync(connectionstring);
            var reader = await conn.QueryMultipleAsync(sql: sprocName, commandType: CommandType.StoredProcedure);
            var retval1 = await reader.ReadAsync<TResult1>();
            var retval2 = await reader.ReadAsync<TResult2>();
            var retval3 = await reader.ReadAsync<TResult3>();
            return resultAggregator(retval1.ToList(), retval2.ToList(), retval3.ToList());
        }

        /// <summary>
        /// Executes stored procedure with given arguments
        /// </summary>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns></returns>
        public int ExecuteSprocNonQuery(string sprocName, IDictionary<string, object> parameters)
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = Connection.Connect(connectionstring);
            var retval = conn.Execute(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            return retval;
        }


        /// <summary>
        /// Executes stored procedure with given arguments
        /// </summary>
        /// <param name="sprocName">Name of stored procedure</param>
        /// <param name="parameters">Stored Procedure Parameters</param>
        /// <returns></returns>
        public async Task<int> ExecuteSprocNonQueryAsync(string sprocName, IDictionary<string, object> parameters)
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);
            using var conn = await Connection.ConnectAsync(connectionstring);
            var retval = await conn.ExecuteAsync(sql: sprocName, commandType: CommandType.StoredProcedure, param: dynamicParameters);
            return retval;
        }

        /// <summary>
        /// Converts Parameters passed as Keyvalue pairs in a dictionary to Dapper DynamicParameters
        /// </summary>
        /// <param name="parameters">Name of stored procedure</param>
        /// <returns></returns>
        public DynamicParameters ConvertToDynamicParam(IDictionary<string, object> parameters, string? outParameter = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            foreach (KeyValuePair<string, object> parameter in parameters)
            {
                if (parameter.Key == outParameter)
                {
                    dynamicParameters.Add(outParameter, null, dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
                }
                else
                {
                    dynamicParameters.Add(parameter.Key, parameter.Value);
                }

            }
            return dynamicParameters;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sprocName"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<(bool Success, string Message)> ExecuteSprocQueryWithMessageAsync(string sprocName, IDictionary<string, object> parameters)
        {
            DynamicParameters dynamicParameters = ConvertToDynamicParam(parameters);

            using var conn = Connection.Connect(connectionstring);

            var result = await conn.QueryFirstOrDefaultAsync<dynamic>(sql: sprocName, param: dynamicParameters, commandType: CommandType.StoredProcedure);
           
            if (result == null)
            {
                return (false, "No result returned from stored procedure.");
            }
            else
            {
                // Use dynamic result safely (Dapper is case-insensitive)
                bool isSuccess = result.IsSuccess ?? false;
                string message = result.Message ?? "No message returned.";

                return (isSuccess, message);
            }       
        }
    }
}

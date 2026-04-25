using MyOffice.Models;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace MyOffice.Repositories
{
    public class MyOfficeAcpdRepository
    {
        private readonly IConfiguration _configuration;

        public MyOfficeAcpdRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private SqlConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }
        // 取全部
        public async Task<IEnumerable<MyOfficeAcpd>> GetAllAsync()
        {
            using var conn = CreateConnection();

            var result = await conn.QueryAsync<MyOfficeAcpd>(
                "usp_MyOffice_ACPD_GetAll",
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        // 取單筆
        public async Task<MyOfficeAcpd?> GetByIdAsync(string id)
        {
            using var conn = CreateConnection();

            var result = await conn.QueryFirstOrDefaultAsync<MyOfficeAcpd>(
                "usp_MyOffice_ACPD_GetById",
                new { ACPD_SID = id },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        // 新增
        public async Task<string> CreateAsync(MyOfficeAcpd entity)
        {
            using var conn = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@ACPD_Cname", entity.ACPD_Cname);
            parameters.Add("@ACPD_Ename", entity.ACPD_Ename);
            parameters.Add("@ACPD_Sname", entity.ACPD_Sname);
            parameters.Add("@ACPD_Email", entity.ACPD_Email);
            parameters.Add("@ACPD_Status", entity.ACPD_Status ?? 0);
            parameters.Add("@ACPD_Stop", entity.ACPD_Stop ?? false);
            parameters.Add("@ACPD_StopMemo", entity.ACPD_StopMemo);
            parameters.Add("@ACPD_LoginID", entity.ACPD_LoginID);
            parameters.Add("@ACPD_LoginPWD", entity.ACPD_LoginPWD);
            parameters.Add("@ACPD_Memo", entity.ACPD_Memo);
            parameters.Add("@ACPD_NowID", entity.ACPD_NowID);

            parameters.Add("@NewId", dbType: DbType.String, size: 20, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "usp_MyOffice_ACPD_Create",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<string>("@NewId").Trim();
        }

        // 更新
        public async Task<int> UpdateAsync(MyOfficeAcpd entity)
        {
            using var conn = CreateConnection();

            var rows = await conn.QuerySingleAsync<int>(
                "usp_MyOffice_ACPD_Update",
                new
                {
                    entity.ACPD_SID,
                    entity.ACPD_Cname,
                    entity.ACPD_Ename,
                    entity.ACPD_Sname,
                    entity.ACPD_Email,
                    ACPD_Status = entity.ACPD_Status ?? 0,
                    ACPD_Stop = entity.ACPD_Stop ?? false,
                    entity.ACPD_StopMemo,
                    entity.ACPD_LoginID,
                    entity.ACPD_LoginPWD,
                    entity.ACPD_Memo,
                    entity.ACPD_UPDID
                },
                commandType: CommandType.StoredProcedure
            );

            return rows;
        }
        //  刪除
        public async Task<int> DeleteAsync(string id)
        {
            using var conn = CreateConnection();

            var rows = await conn.QuerySingleAsync<int>(
                "usp_MyOffice_ACPD_Delete",
                new { ACPD_SID = id },
                commandType: CommandType.StoredProcedure
            );

            return rows;
        }
    }
}

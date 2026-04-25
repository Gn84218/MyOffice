using BackendTest.DTOs;
using MyOffice.Models;
using MyOffice.Repositories;
using MyOffice.Results;

namespace MyOffice.Services
{
    public class MyOfficeAcpdService
    {
        private readonly MyOfficeAcpdRepository _repository;

        public MyOfficeAcpdService(MyOfficeAcpdRepository repository)
        {
            _repository = repository;
        }

        //取全部
        public async Task<ApiResult<IEnumerable<MyOfficeAcpdResponse>>> GetAllAsync()
        {
            try
            {
                var data = await _repository.GetAllAsync();

                var response = data.Select(x => new MyOfficeAcpdResponse(
                    x.ACPD_SID.Trim(),
                    x.ACPD_Cname,
                    x.ACPD_Ename,
                    x.ACPD_Sname,
                    x.ACPD_Email,
                    x.ACPD_Status,
                    x.ACPD_Stop,
                    x.ACPD_StopMemo,
                    x.ACPD_LoginID,
                    x.ACPD_LoginPWD,
                    x.ACPD_Memo,
                    x.ACPD_NowDateTime,
                    x.ACPD_NowID,
                    x.ACPD_UPDDateTime,
                    x.ACPD_UPDID
                ));

                return ApiResult<IEnumerable<MyOfficeAcpdResponse>>.Ok(response);
            }
            catch (Exception ex)
            {
                return ApiResult<IEnumerable<MyOfficeAcpdResponse>>.Error(ex.Message);
            }
        }

        //茶單筆
        public async Task<ApiResult<MyOfficeAcpdResponse>> GetByIdAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return ApiResult<MyOfficeAcpdResponse>.BadRequest("找不到id");

                var data = await _repository.GetByIdAsync(id);

                if (data == null)
                    return ApiResult<MyOfficeAcpdResponse>.NotFound("找不到資料");

                var response = ToResponse(data);
                return ApiResult<MyOfficeAcpdResponse>.Ok(response);
            }
            catch (Exception ex)
            {
                return ApiResult<MyOfficeAcpdResponse>.Error(ex.Message);
            }
        }

        //新增
        public async Task<ApiResult<object>> CreateAsync(CreateMyOfficeAcpdRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.AcpdCname))
                    return ApiResult<object>.BadRequest("AcpdCname is required.");

                if (string.IsNullOrWhiteSpace(request.AcpdLoginID))
                    return ApiResult<object>.BadRequest("LoginID is required.");

                var entity = new MyOfficeAcpd
                {
                    ACPD_Cname = request.AcpdCname,
                    ACPD_Ename = request.AcpdEname,
                    ACPD_Sname = request.AcpdSname,
                    ACPD_Email = request.AcpdEmail,
                    ACPD_Status = request.AcpdStatus ?? 0,
                    ACPD_Stop = request.AcpdStop ?? false,
                    ACPD_StopMemo = request.AcpdStopMemo,
                    ACPD_LoginID = request.AcpdLoginID,
                    ACPD_LoginPWD = request.AcpdLoginPWD,
                    ACPD_Memo = request.AcpdMemo,
                    ACPD_NowID = request.AcpdNowID
                };

                var newId = await _repository.CreateAsync(entity);

                return ApiResult<object>.Created(new { id = newId });
            }
            catch (Exception ex)
            {
                return ApiResult<object>.Error(ex.Message);
            }
        }

        //更新
        public async Task<ApiResult<object>> UpdateAsync(string id, UpdateMyOfficeAcpdRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return ApiResult<object>.BadRequest("id不能為空");

                if (string.IsNullOrWhiteSpace(request.AcpdCname))
                    return ApiResult<object>.BadRequest("名稱不能為空");

                if (string.IsNullOrWhiteSpace(request.AcpdLoginID))
                    return ApiResult<object>.BadRequest("登入id不能為空");

                var exists = await _repository.GetByIdAsync(id);

                if (exists == null)
                    return ApiResult<object>.NotFound("找不到數據");

                var entity = new MyOfficeAcpd
                {
                    ACPD_SID = id,
                    ACPD_Cname = request.AcpdCname,
                    ACPD_Ename = request.AcpdEname,
                    ACPD_Sname = request.AcpdSname,
                    ACPD_Email = request.AcpdEmail,
                    ACPD_Status = request.AcpdStatus ?? 0,
                    ACPD_Stop = request.AcpdStop ?? false,
                    ACPD_StopMemo = request.AcpdStopMemo,
                    ACPD_LoginID = request.AcpdLoginID,
                    ACPD_LoginPWD = request.AcpdLoginPWD,
                    ACPD_Memo = request.AcpdMemo,
                    ACPD_UPDID = request.AcpdUPDID
                };

                var rows = await _repository.UpdateAsync(entity);

                if (rows == 0)
                    return ApiResult<object>.NotFound("沒有更新任何資料");

                return ApiResult<object>.Ok(new { id = id, message = "更新成功" });
            }
            catch (Exception ex)
            {
                return ApiResult<object>.Error(ex.Message);
            }
        }

        //  刪除
        public async Task<ApiResult<object>> DeleteAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return ApiResult<object>.BadRequest("id不能為空");
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                    return ApiResult<object>.NotFound("找不到數據");
                var rows = await _repository.DeleteAsync(id);
                if (rows == 0)
                    return ApiResult<object>.NotFound("沒有刪除任何資料");
                return ApiResult<object>.Ok(new { id = id, message = "刪除成功" });
            }
            catch (Exception ex)
            {
                return ApiResult<object>.Error(ex.Message);
            }
        }

        //共用轉換
        private static MyOfficeAcpdResponse ToResponse(MyOfficeAcpd x)
        {
            return new MyOfficeAcpdResponse(
                x.ACPD_SID.Trim(),
                x.ACPD_Cname,
                x.ACPD_Ename,
                x.ACPD_Sname,
                x.ACPD_Email,
                x.ACPD_Status,
                x.ACPD_Stop,
                x.ACPD_StopMemo,
                x.ACPD_LoginID,
                x.ACPD_LoginPWD,
                x.ACPD_Memo,
                x.ACPD_NowDateTime,
                x.ACPD_NowID,
                x.ACPD_UPDDateTime,
                x.ACPD_UPDID
            );
        }

    }


}

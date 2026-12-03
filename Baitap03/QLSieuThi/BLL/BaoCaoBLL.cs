using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using QLSieuThi.DAL;
using QLSieuThi.DTO;

namespace QLSieuThi.BLL
{
    public class BaoCaoBLL
    {
        private readonly BaoCaoDAL _dal = new BaoCaoDAL();

        public Task<List<BaoCaoDoanhThuDTO>> TaiBaoCaoDoanhThuAsync(
            IProgress<int>? progress,
            CancellationToken cancellationToken)
            => _dal.LayBaoCaoDoanhThuNangAsync(progress, cancellationToken);

        public DonHangRealtimeDTO LayDuLieuDongBoRealtime()
            => _dal.QuetDuLieuRealtime();
    }
}

using DataExportApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataExportApp.Application.Interfaces
{
    public interface IRecordRepository
    {
        Task AddAsync(Record record, CancellationToken cancellationToken = default);
        Task<List<Record>> GetAllAsync(CancellationToken cancellationToken = default);

    }
}

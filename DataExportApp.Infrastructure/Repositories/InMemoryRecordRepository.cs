using DataExportApp.Application.Interfaces;
using DataExportApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataExportApp.Infrastructure.Repositories
{
    public class InMemoryRecordRepository : IRecordRepository
    {
        private readonly List<Record> _records = new();
        private readonly object _lock = new();

        public Task AddAsync(Record record, CancellationToken cancellationToken = default)
        {
            lock (_lock)
            {
                _records.Add(record);
            }
            return Task.CompletedTask;
        }

        public Task<List<Record>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            lock (_lock)
            {
                // Return a shallow copy to avoid external mutation
                return Task.FromResult(_records.ToList());
            }
        }

    }
}

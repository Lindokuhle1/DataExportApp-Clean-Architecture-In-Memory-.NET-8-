using DataExportApp.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DataExportApp.Application.Records.Queries
{
    public class ExportRecordsQuery : IRequest<byte[]>
    {
        public string? StatusEquals { get; set; }
    }

    public class ExportRecordsQueryHandler : IRequestHandler<ExportRecordsQuery, byte[]>
    {
        private readonly IRecordRepository _repository;

        public ExportRecordsQueryHandler(IRecordRepository repository)
        {
            _repository = repository;
        }

        public async Task<byte[]> Handle(ExportRecordsQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(request.StatusEquals))
            {
                items = items
                    .Where(i => string.Equals(i.Status, request.StatusEquals, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Build CSV (with minimal escaping)
            var sb = new StringBuilder();
            sb.AppendLine("Id,Name,CreatedDate,Status");

            foreach (var r in items)
            {
                sb.AppendLine(
                    string.Join(",", new[]
                    {
                        Csv(r.Id.ToString()),
                        Csv(r.Name),
                        Csv(r.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss")),
                        Csv(r.Status)
                    })
                );
            }

            // Convert to bytes (UTF-8)
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        // Simple helper to escape values for CSV
        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            // If value contains comma, quote, or newline, wrap in quotes and escape quotes
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                value = "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}

using DataExportApp.Domain.Entities;
using MediatR;
using DataExportApp.Application.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DataExportApp.Application.Records.Commands
{
    public class AddRecordCommand : IRequest<Unit>
    {
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class AddRecordCommandHandler : IRequestHandler<AddRecordCommand, Unit>
    {
        private readonly IRecordRepository _recordRepository;

        public AddRecordCommandHandler(IRecordRepository recordRepository)
        {
            _recordRepository = recordRepository;
        }

        public async Task<Unit> Handle(AddRecordCommand request, CancellationToken cancellationToken)
        {
            var record = new Record
            {
                Name = request.Name,
                Status = request.Status,
                CreatedDate = DateTime.Now
            };

            await _recordRepository.AddAsync(record, cancellationToken);
            return Unit.Value;
        }
    }
}

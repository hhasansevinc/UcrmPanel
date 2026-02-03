using Application.ResultPattern;
using Domain.Dtos;
using MediatR;

namespace Application.Features.MemberFeature.GetProcedureStatuses;

public record GetProcedureStatusesCommand(int MemberNumber) : IRequest<DataResult<List<StoredProcedureCheckResult>>>;

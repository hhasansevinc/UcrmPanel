using Application.ResultPattern;
using Domain.Enums;
using MediatR;

namespace Application.Features.MemberFeature.WriteStoredProcedure;

public record WriteStoredProcedureCommand(StoredProcedures StoredProcedures, int MemberNumber) : IRequest<Result>;

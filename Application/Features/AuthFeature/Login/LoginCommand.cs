using Application.ResultPattern;
using MediatR;

namespace Application.Features.AuthFeature.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<DataResult<LoginCommandResponse>>;

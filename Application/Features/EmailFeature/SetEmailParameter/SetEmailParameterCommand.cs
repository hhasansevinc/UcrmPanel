using Application.ResultPattern;
using MediatR;

namespace Application.Features.EmailFeature.SetEmailParameter;

public sealed record SetEmailParameterCommand(int Id,
                                              string ParameterName,
                                              string Smtp,
                                              int Port,
                                              bool Ssl,
                                              string Email,
                                              string Password,
                                              string MailUserName): IRequest<Result>;

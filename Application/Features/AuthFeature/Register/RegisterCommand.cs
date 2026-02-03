using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.ResultPattern;
using MediatR;

namespace Application.Features.AuthFeature.Register
{
    public sealed record RegisterCommand(string Email , string Password , string PasswordConfirm , int DistributorId) : IRequest<Result>;

}

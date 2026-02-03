using Application.ResultPattern;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.DistributorFeature.SetDistributorInvoiceInfo
{
    public sealed record SetDistributorInvoiceInfoCommand(int Id,
                                                          int DistributorId,
                                                          string Title,
                                                          string TaxOffice,
                                                          string TaxNumber,
                                                          string AddressStreet,
                                                          string AddressDistrict,
                                                          string AddressAvenue,
                                                          int AddressPostalCode,
                                                          string AddressCity,
                                                          string AddressTown,
                                                          string AddressCountry,
                                                          string PhoneNumber,
                                                          bool IsEInvoiceRegistered,
                                                          bool IsDefaultInfo) : IRequest<Result>;


}

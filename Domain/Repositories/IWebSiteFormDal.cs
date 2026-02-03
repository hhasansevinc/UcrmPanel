using Domain.Abstract;
using Domain.Entities;

namespace Domain.Repositories;
public interface IWebSiteFormDal : IRepository<WebSiteForm>
{
    Task<int> GetDemoRequestCount();
}


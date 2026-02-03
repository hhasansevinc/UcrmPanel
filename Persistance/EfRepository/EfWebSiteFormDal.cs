using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfWebSiteFormDal : Repository<WebSiteForm>, IWebSiteFormDal
{
    public EfWebSiteFormDal(EfContext context) : base(context)
    {
    }

    public async Task<int> GetDemoRequestCount()
    {
        return await context.Set<WebSiteForm>().Where(w => w.isDemoRequest == true).CountAsync();
    }
}

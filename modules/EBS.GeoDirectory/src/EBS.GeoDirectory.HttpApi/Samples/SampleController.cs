using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace EBS.GeoDirectory.Samples;

[Area(GeoDirectoryRemoteServiceConsts.ModuleName)]
[RemoteService(Name = GeoDirectoryRemoteServiceConsts.RemoteServiceName)]
[Route("api/GeoDirectory/sample")]
public class SampleController : GeoDirectoryController, ISampleAppService
{
    private readonly ISampleAppService _sampleAppService;

    public SampleController(ISampleAppService sampleAppService)
    {
        _sampleAppService = sampleAppService;
    }

    [HttpGet]
    public async Task<SampleDto> GetAsync()
    {
        return await _sampleAppService.GetAsync();
    }

    [HttpGet]
    [Route("authorized")]
    [Authorize]
    public async Task<SampleDto> GetAuthorizedAsync()
    {
        return await _sampleAppService.GetAsync();
    }
}

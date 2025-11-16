using AgilionBackend.Models.Dtos;
using AgilionBackend.Models.Responses;
using AgilionBackend.Services.Interfaces;

namespace AgilionBackend.Endpoints
{
    public static class RoundEndpoints
    {
        public static void MapRoundEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/rounds").WithTags("Rounds");

            group.MapPost("/start", async (IRoundService service, RoundCreateRequest request) =>
            {
                try
                {
                    var result = await service.StartRoundAsync(request);
                    return BaseResponse.Success(result);
                }
                catch (BaseResponseException ex)
                {
                    
                    return BaseResponse.Fail(ex.ErrorCode);
                }

               
            });

            group.MapGet("/active/{roomCode}", async (IRoundService service, int roomCode) =>
            {

                try
                {
                    var result = await service.GetActiveRoundAsync(roomCode);
                    return BaseResponse.Success(result!);
                }
                catch (BaseResponseException ex)
                {
                    
                    return BaseResponse.Fail(ex.ErrorCode);
                }

              
            });

            group.MapPost("/reveal/{roomCode}", async (IRoundService service, int roomCode) =>
            {

                try
                {
                    var result = await service.RevealRoundAsync(roomCode);
                    return BaseResponse.Success(result!);
                }
                catch (BaseResponseException ex)
                {
                    
                    return BaseResponse.Fail(ex.ErrorCode);
                }

                
            });
        }
    }
}

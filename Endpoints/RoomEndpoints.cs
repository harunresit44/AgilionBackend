using AgilionBackend.Models.Dtos;
using AgilionBackend.Services.Interfaces;
using AgilionBackend.Models.Responses;

namespace AgilionBackend.Endpoints
{
    public static class RoomEndpoints
    {
        public static void MapRoomEndpoints(this WebApplication app)
        {
            var roomGroup = app.MapGroup("/api/rooms").WithTags("Rooms");

            roomGroup.MapPost("/", async (RoomCreateRequest create, IRoomService service) =>
            {
                try
                {
                    var result = await service.CreateRoomAsync(create);
                    return BaseResponse.Success(result);
                }
                catch (BaseResponseException ex)
                {
                    return BaseResponse.Fail(ex.ErrorCode);
                }
            });


            roomGroup.MapGet("/{code:int}", async (int? code, IRoomService service) =>
            {
                try
                {
                    var room = await service.GetRoomByCodeAsync(code);
                    return BaseResponse.Success(room!);
                }
                catch (BaseResponseException ex)
                {
                    return BaseResponse.Fail(ex.ErrorCode);
                }
                
            });

            roomGroup.MapGet("/", async (IRoomService service) =>
            {
                var rooms = await service.GetAllRoomsAsync();
                return Results.Ok(rooms);
            });

            roomGroup.MapDelete("/{code:int}", async (int? code, IRoomService service) =>
            {
                try
                {
                    var deleted = await service.DeleteRoomAsync(code);
                    return BaseResponse.Success(deleted);
                }
                catch (BaseResponseException ex)
                {
                    
                    return BaseResponse.Fail(ex.ErrorCode);
                }
                
            });
        }
    }
}

using AgilionBackend.Models.Dtos;
using AgilionBackend.Models.Responses;
using AgilionBackend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgilionBackend.Endpoints
{
    public static class ParticipantEndpoints
    {
        public static void MapParticipantEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/participants").WithTags("Participants");

            // ✅ Odaya katıl
            group.MapPost("/join", async (
                [FromBody] ParticipantCreateRequest request,
                IParticipantService participantService) =>
            {
                try
                {
                     var result = await participantService.JoinRoomAsync(request);
                    return BaseResponse.Success(result);
                }
                catch (BaseResponseException ex)
                {
                    
                    return BaseResponse.Fail(ex.ErrorCode);
                }

               
            });


            // ✅ Odaya ait katılımcıları getir
            group.MapGet("/room/{roomCode:int}", async (
                int roomCode,
                IParticipantService participantService) =>
            {
                try
                {
                    var participants = await participantService.GetParticipantsAsync(roomCode);
                    return BaseResponse.Success(participants);
                }
                catch (BaseResponseException ex)
                {
                    
                    return BaseResponse.Fail(ex.ErrorCode);
                }

              
            });



            // ✅ Katılımcıyı sil (odadan çıkar)
            group.MapDelete("/{participantId:int}", async (
                int participantId,
                IParticipantService participantService) =>
            {
                try
                {
                    var success = await participantService.RemoveParticipantAsync(participantId);
                    return BaseResponse.Success(success);
                }
                catch (BaseResponseException ex)
                {
                    
                    return BaseResponse.Fail(ex.ErrorCode);
                }

              
            });


        }
    }
}

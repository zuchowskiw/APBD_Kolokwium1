using APBD_Kolokwium.DTOs;

namespace APBD_Kolokwium.Services;

public interface IDbService
{
    Task<GetOrdersDto> GetOrders(int id);
}
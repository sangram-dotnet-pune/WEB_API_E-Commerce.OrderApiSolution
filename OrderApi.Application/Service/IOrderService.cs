using OrderApi.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderApi.Application.Service
{
    public interface IOrderService
    {

        Task<IEnumerable<OrderDTO>> GetOrderByClientId(int clientId);
        Task <OrderDetailDTO> GetOrderDetails(int orderId);
    }
}

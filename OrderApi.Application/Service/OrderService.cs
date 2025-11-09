using OrderApi.Application.DTOs;
using OrderApi.Application.DTOs.Conversions;
using OrderApi.Application.Interface;
using Polly;
using Polly.Registry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace OrderApi.Application.Service
{
    public class OrderService(IOrder orderInterface,HttpClient client,
        ResiliencePipelineProvider<string> resiliencePipeline) : IOrderService
    {

        //get product

        public async Task<ProductDTO> GetProduct(int productId)
        {
            var getProduct = await client.GetAsync($"http://localhost:5003/api/product/{productId}");

            if (!getProduct.IsSuccessStatusCode)
            {
                return null!;
            }

            var product = await getProduct.Content.ReadFromJsonAsync<ProductDTO>();

            return product!;

        }

        //get user

        public async Task<AppUserDTO> GetUser(int userId)
        {
            var getUser = await client.GetAsync($"http://localhost:5000/api/Authentication/{userId}");

            if (!getUser.IsSuccessStatusCode)
            {
                return null!;
            }

            var product = await getUser.Content.ReadFromJsonAsync<AppUserDTO>();

            return product!;
        }
        public async Task<IEnumerable<OrderDTO>> GetOrderByClientId(int clientId)
        {
          var orders=await orderInterface.GetOrderAsync(o=>o.ClientId == clientId);
            if (!orders.Any()) return null!;

            var (_, _orders) = OrderConversion.FromEntity(null!, orders);

            return _orders!;

        }

        public async Task<OrderDetailDTO> GetOrderDetails(int orderId)
        {
            var order = await orderInterface.FindByIdAsync(orderId);
            if(order is null || order.Id < 0)
            {
                return null!;
            }
            var retryPipeline = resiliencePipeline.GetPipeline("my-retry-pipeline");

            var productDTO = await retryPipeline.ExecuteAsync(async token=>await GetProduct(order.ProductId));

            var appUserDTO = await retryPipeline.ExecuteAsync(async token => await GetUser(order.ClientId));


            return new OrderDetailDTO(
     order.Id,
     productDTO.Id,
     appUserDTO.Id,
     appUserDTO.Name,
     appUserDTO.Email,
     appUserDTO.TelephoneNumber,
     productDTO.Name,
     order.PurchaseQuantity,
     productDTO.Price,
     productDTO.Price * order.PurchaseQuantity,
     order.OrderedDate
         );


        }
    }
}

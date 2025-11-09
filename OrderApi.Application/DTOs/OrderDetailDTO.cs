using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace OrderApi.Application.DTOs
{
    public record OrderDetailDTO
   (
       [Required] int Orderld,
[Required] int Productid,
[Required] int Client,
[Required]string Name,
[Required , EmailAddress] string Email,
[Required] string TelephoneNumber,
[Required] string ProductName,
[Required] int PurchaseQuantity,
[Required , DataType(DataType.Currency)] decimal UnitPrice,
[Required , DataType(DataType.Currency)] decimal TotatPrice,
[Required] DateTime OrderedDate

        );

}

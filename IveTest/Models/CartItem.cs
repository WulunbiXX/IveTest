using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace IveTest.Models
{
    public class CartItem
    {
        public Guid ProductId { get; set; }       // 商品 ID

        public string ProductName { get; set; }  // 商品名稱

        public int Quantity { get; set; }        // 數量

        public decimal Price { get; set; }       // 單價

        public string ImageUrl { get; set; }     // 商品圖片
    }

}

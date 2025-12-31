using IveTest.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace IveTest.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "Cart";

        // 顯示購物車
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        // 接收 Add To Cart 表單
        [HttpPost]
        public IActionResult Index(Guid productId, string name, decimal price, int quantity)
        {
            // 先讀取 Session 裡的購物車
            var cart = GetCartFromSession();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = name,
                    Price = price,
                    Quantity = quantity
                });
            }

            SaveCartToSession(cart);
            return RedirectToAction("Index"); // 加完商品後顯示購物車頁面
        }

        public IActionResult RemoveFromCart(Guid productId) 
        { 
            var cart = GetCartFromSession(); 

            var item = cart.FirstOrDefault(c => c.ProductId == productId); 
            if (item != null) 
            { 
                cart.Remove(item); 
            } 

            SaveCartToSession(cart); 
            return RedirectToAction("Index"); 
        }

        // 增加數量
        public IActionResult IncreaseQuantity(Guid productId) 
        { 
            var cart = GetCartFromSession(); 
            var item = cart.FirstOrDefault(c => c.ProductId == productId); 
            if (item != null) 
            { 
                item.Quantity++; 
            } 
            SaveCartToSession(cart); 
            return RedirectToAction("Index"); 
        }

        // 減少數量
        public IActionResult DecreaseQuantity(Guid productId)
        {
            var cart = GetCartFromSession(); var item = cart.FirstOrDefault(c => c.ProductId == productId); if (item != null)
            {
                if (item.Quantity > 1) { item.Quantity--; }
                else
                {
                    cart.Remove(item);  // 如果數量減到 0，就移除商品
                } 
            } 
            SaveCartToSession(cart); 
            return RedirectToAction("Index"); 
        }

        [HttpPost]
        public IActionResult UpdateQuantity(Guid productId, int quantity)
        {
            var cart = GetCartFromSession(); 
            var item = cart.FirstOrDefault(c => c.ProductId == productId); 

            if (item != null)
            {
                if (quantity > 0)
                {
                    item.Quantity = quantity;  
                } 
                else 
                { 
                    cart.Remove(item);  
                } 
            } 
            SaveCartToSession(cart); 
            return RedirectToAction("Index"); 
        }


        private List<CartItem> GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            return string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson);
        }

        private void SaveCartToSession(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }
    }


}

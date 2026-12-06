using liaqatiV10.Models;

namespace liaqatiV10.Pages.Cart
{
    public class CartModel : PageModel
    {
        private readonly IRepoCart repoCart;
        private readonly IRepoOrder repoOrder;
        private readonly IRepoOrder_Details repoOrder_Details;
        private readonly UserManager<User> _userManager;
        private readonly IRepoUser _user;
        private readonly NotificationService _notifications;

        public CartModel(
            IRepoCart repoCart,
            IRepoOrder repoOrder,
            IRepoOrder_Details repoOrder_Details,
            UserManager<User> userManager,
            IRepoUser user,
            NotificationService notifications)
        {
            this.repoCart = repoCart;
            this.repoOrder = repoOrder;
            this.repoOrder_Details = repoOrder_Details;
            _userManager = userManager;
            _user = user;
            _notifications = notifications;
        }

        [BindProperty(SupportsGet = true)]
        public List<CartItem>? CartItems { get; set; }

        [BindProperty(SupportsGet = true)]
        public double? Total { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? address { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            CartItems = await repoCart.GetCartItems();
            Total = CartItems.Sum(cart => cart.Quantity * cart.UnitPrice);
            address = user.Address;
            return Page();
        }

        public async Task<IActionResult> OnPostIncreaseAsync(string id)
        {
            await repoCart.AddToCart(id);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDecreaseAsync(string id)
        {
            await repoCart.RemoveItem(id);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            await repoCart.RemoveItemFromCart(id);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddOrderAsync()
        {
            var buyer = await _userManager.GetUserAsync(User);
            if (buyer == null)
            {
                return Challenge();
            }

            CartItems = await repoCart.GetCartItems();
            if (CartItems == null || CartItems.Count == 0)
            {
                return RedirectToPage();
            }

            double itemsTotal = CartItems.Sum(cart => cart.Quantity * cart.UnitPrice);
            double shippingCost = 20;
            double orderTotal = itemsTotal + shippingCost;

            Order order = new Order()
            {
                Id = CommonMethods.Id_Guid(),
                UserId = buyer.Id,
                OrderStatus = 0,
                CreatedDate = DateTime.Now,
                DiscountCode = "0",
                OrderDate = DateTime.Now,
                TotalPrice = orderTotal,
            };

            await repoOrder.AddEntityAsync(order);

            foreach (CartItem cartItem in CartItems)
            {
                Order_Details order_Details = new Order_Details()
                {
                    Id = CommonMethods.Id_Guid(),
                    ServiceId = cartItem.ServiceId,
                    CreatedDate = DateTime.Now,
                    OrderId = order.Id,
                    Price = cartItem.UnitPrice,
                    Quantity = cartItem.Quantity,
                };
                await repoOrder_Details.AddEntityAsync(order_Details);
            }

            await repoCart.RemoveAllItem(CartItems);

            var buyerName = string.Join(" ", new[] { buyer.Fname, buyer.Lname }.Where(s => !string.IsNullOrEmpty(s)));
            await _notifications.CreateAsync(buyer.Id, "تم إنشاء طلبك", $"تم إنشاء طلبك بنجاح ({CartItems.Count} عناصر) بقيمة {orderTotal:N0}$ وسيبدأ بمعالجته قريباً.");
            await _notifications.CreateForAdminsAsync("طلب جديد", $"طلب جديد من {(string.IsNullOrEmpty(buyerName) ? buyer.Email : buyerName)} بقيمة {orderTotal:N0}$");

            return RedirectToPage("/Orders/Index");
        }

        public async Task<IActionResult> OnPostUpdateAddressAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            user.Address = address;
            await _user.UpdateEntityAsync(user);
            return RedirectToPage();
        }
    }
}

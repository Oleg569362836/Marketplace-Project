using System.Text.Json;

namespace DeliverySystem.Services
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public interface ICartService
    {
        List<CartItem> GetItems();
        void Add(int productId, int quantity = 1);
        void Update(int productId, int quantity);
        void Remove(int productId);
        void Clear();
    }

    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _http;
        private const string Key = "cart";

        public CartService(IHttpContextAccessor http)
        {
            _http = http;
        }

        private ISession Session => _http.HttpContext!.Session;

        public List<CartItem> GetItems()
        {
            var json = Session.GetString(Key);
            if (string.IsNullOrEmpty(json)) return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void Save(List<CartItem> items)
        {
            Session.SetString(Key, JsonSerializer.Serialize(items));
        }

        public void Add(int productId, int quantity = 1)
        {
            var items = GetItems();
            var existing = items.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null)
                existing.Quantity += quantity;
            else
                items.Add(new CartItem { ProductId = productId, Quantity = quantity });
            Save(items);
        }

        public void Update(int productId, int quantity)
        {
            var items = GetItems();
            var item = items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return;
            if (quantity <= 0) items.Remove(item);
            else item.Quantity = quantity;
            Save(items);
        }

        public void Remove(int productId)
        {
            var items = GetItems();
            items.RemoveAll(i => i.ProductId == productId);
            Save(items);
        }

        public void Clear()
        {
            Session.Remove(Key);
        }
    }
}
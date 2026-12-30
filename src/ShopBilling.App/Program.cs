using ShopBilling.Core;

BillingService service = new BillingService();

void PrintBill(string name, List<CartItem> items, string? coupon)
{
    decimal subtotal = service.GetSubtotal(items);
    decimal discount = service.GetDiscount(subtotal, coupon);
    decimal total = service.GetTotal(subtotal, discount);

    Console.WriteLine(
        $"{name}: {subtotal:F2} | {discount:F2} | {total:F2}");
}

PrintBill("Bill 1", new List<CartItem>
{
    new CartItem("Bag", 800, 1),
    new CartItem("Shoes", 800, 1)
}, null);

PrintBill("Bill 2", new List<CartItem>
{
    new CartItem("Pen", 50, 10),
    new CartItem("Book", 500, 1)
}, "SAVE10");

PrintBill("Bill 3", new List<CartItem>
{
    new CartItem("Notebook", 50, 1)
}, null);
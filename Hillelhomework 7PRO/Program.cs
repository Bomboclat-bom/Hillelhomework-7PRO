using Hillelhomework_7PRO;


Console.WriteLine(" TASK 1: Queue (Receiving) ");
ReceivingQueue receiving = new ReceivingQueue();
receiving.AddProduct("Laptop");
receiving.AddProduct("Monitor");
receiving.AddProduct("Keyboard");
receiving.Peek();
receiving.ProcessAll();

Console.WriteLine(" TASK 1: Stack (Truck) ");
TruckStack truck = new TruckStack();
truck.LoadProduct("Box A");
truck.LoadProduct("Box B");
truck.LoadProduct("Box C");
truck.PeekTop();
truck.UnloadAll();

Console.WriteLine("TASK 2: Catalog & VIP ");
ProductCatalog catalog = new ProductCatalog();
catalog.AddProduct(1001, "Laptop Dell XPS");
catalog.AddProduct(1002, "Monitor LG 27");
catalog.AddProduct(1003, "Keyboard Logitech");
catalog.FindProduct(1002);
catalog.FindProduct(9999);
catalog.PrintAllProducts();

catalog.AddVipClient(305, "Charlie Brown");
catalog.AddVipClient(101, "Alice Smith");
catalog.AddVipClient(203, "Bob Johnson");
catalog.PrintVipReport();

Console.WriteLine(" TASK 3: Movement History ");
MovementHistory history = new MovementHistory();
history.AddMovement("Zone A — Receiving");
history.AddMovement("Zone C — Storage");
history.AddMovement("Zone D — Shipping");
history.InsertAfter("Zone A — Receiving", "Zone B — Quality Check");
history.AddToStart("Gate — Entry");
history.PrintHistory("Diamond Ring");

Console.WriteLine(" TASK 4: Performance Test ");
PerformanceTest test = new PerformanceTest();
test.Run();
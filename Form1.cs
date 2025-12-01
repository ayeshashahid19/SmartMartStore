using Microsoft.EntityFrameworkCore;
namespace SmartMartProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var context = new SmartContext())
            {
                // Apply migrations (optional convenience)
                context.Database.Migrate();

                if (!context.Customers.Any())
                {
                    // Seed 3 customers
                    var c1 = new Customer { Name = "Ali Khan", City = "Lahore" };
                    var c2 = new Customer { Name = "Ayesha Shah", City = "Karachi" };
                    var c3 = new Customer { Name = "Bilal Ahmed", City = "Islamabad" };
                    context.Customers.AddRange(c1, c2, c3);

                    // Seed 4 products
                    var p1 = new Product { ProductName = "Milk 1L", Category = "Dairy" };
                    var p2 = new Product { ProductName = "Bread", Category = "Bakery" };
                    var p3 = new Product { ProductName = "Eggs 12pc", Category = "Dairy" };
                    var p4 = new Product { ProductName = "Chocolate Bar", Category = "Confectionery" };
                    context.Products.AddRange(p1, p2, p3, p4);

                    context.SaveChanges(); // ensure IDs

                    // Seed 5 sales records
                    context.SalesRecords.AddRange(
                        new SalesRecord { CustomerId = c1.CustomerId, ProductId = p1.ProductId, SaleDate = DateTime.Now.AddDays(-5) },
                        new SalesRecord { CustomerId = c1.CustomerId, ProductId = p2.ProductId, SaleDate = DateTime.Now.AddDays(-4) },
                        new SalesRecord { CustomerId = c2.CustomerId, ProductId = p3.ProductId, SaleDate = DateTime.Now.AddDays(-3) },
                        new SalesRecord { CustomerId = c2.CustomerId, ProductId = p4.ProductId, SaleDate = DateTime.Now.AddDays(-2) },
                        new SalesRecord { CustomerId = c1.CustomerId, ProductId = p3.ProductId, SaleDate = DateTime.Now.AddDays(-1) }
                    );

                    context.SaveChanges();
                }
            }
        }

        private void btnViewPurchases_Click(object sender, EventArgs e)
        {
            using (var context = new SmartContext())
            {
                var q = from c in context.Customers
                        join s in context.SalesRecords on c.CustomerId equals s.CustomerId
                        join p in context.Products on s.ProductId equals p.ProductId
                        select new
                        {
                            CustomerName = c.Name,
                            City = c.City,
                            ProductName = p.ProductName,
                            SaleDate = s.SaleDate
                        };

                dgvResults.DataSource = q.AsNoTracking().ToList();
            }
        }

        private void btnNoPurchases_Click(object sender, EventArgs e)
        {
            using (var context = new SmartContext())
            {
                var q = from c in context.Customers
                        join s in context.SalesRecords on c.CustomerId equals s.CustomerId into salesGroup
                        from sg in salesGroup.DefaultIfEmpty()
                        join p in context.Products on sg != null ? sg.ProductId : 0 equals p.ProductId into prodGroup
                        from pg in prodGroup.DefaultIfEmpty()
                        select new
                        {
                            CustomerName = c.Name,
                            City = c.City,
                            ProductName = pg != null ? pg.ProductName : "No Purchase",
                            SaleDate = sg != null ? sg.SaleDate : (DateTime?)null
                        };

                dgvResults.DataSource = q.AsNoTracking().ToList();
            }

        }

        private void btnSalesPerCustomer_Click(object sender, EventArgs e)
        {
            using (var context = new SmartContext())
            {
                var q = from c in context.Customers
                        join s in context.SalesRecords on c.CustomerId equals s.CustomerId into salesGroup
                        select new
                        {
                            CustomerName = c.Name,
                            TotalPurchasedProducts = salesGroup.Count()
                        };

                dgvResults.DataSource = q.AsNoTracking().ToList();
            }
        }

        private void btnSalesPerCategory_Click(object sender, EventArgs e)
        {
            using (var context = new SmartContext())
            {
                var q = from p in context.Products
                        join s in context.SalesRecords on p.ProductId equals s.ProductId into salesGroup
                        select new
                        {
                            Category = p.Category,
                            TotalSales = salesGroup.Count()
                        };

                // Optionally group by category if many products share category
                var grouped = from item in q
                              group item by item.Category into g
                              select new
                              {
                                  Category = g.Key,
                                  TotalSales = g.Sum(x => x.TotalSales)
                              };

                dgvResults.DataSource = grouped.AsNoTracking().ToList();
            }
        }
    }
}


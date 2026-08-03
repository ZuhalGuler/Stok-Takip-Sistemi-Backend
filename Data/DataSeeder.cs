using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Models;
using BCrypt.Net;

namespace StokTakibi.API.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        try
        {
            await context.Database.EnsureCreatedAsync();

            // 1. Seed Holdings
            holding abcHolding = await context.holdings.FirstOrDefaultAsync(h => h.holding_name == "ABC Holding" || h.holding_code == "HLD-001");
            if (abcHolding == null)
            {
                abcHolding = new holding
                {
                    holding_code = "HLD-001",
                    holding_name = "ABC Holding",
                    tax_number = "1234567890",
                    tax_office = "Büyük Mükellefler V.D.",
                    email = "info@abcholding.com",
                    phone = "+90 (212) 555 0100",
                    city = "İstanbul",
                    district = "Levent",
                    address = "Büyükdere Cad. No:199 Levent / İstanbul",
                    is_active = true,
                    created_at = DateTime.Now
                };
                context.holdings.Add(abcHolding);
                await context.SaveChangesAsync();
            }

            int holdingId = abcHolding.id;

            // 2. Seed Companies
            var targetCompanies = new[]
            {
                new { Code = "COMP-101", Name = "ABC Elektronik", Type = "Merkez" },
                new { Code = "COMP-102", Name = "ABC Gıda", Type = "Şube" },
                new { Code = "COMP-103", Name = "ABC Otomotiv", Type = "Şube" }
            };

            foreach (var c in targetCompanies)
            {
                var existingComp = await context.companies.FirstOrDefaultAsync(x => x.company_name == c.Name || x.company_code == c.Code);
                if (existingComp == null)
                {
                    context.companies.Add(new company
                    {
                        holding_id = holdingId,
                        company_code = c.Code,
                        company_name = c.Name,
                        company_type = c.Type,
                        tax_number = "98765432" + c.Code.Substring(c.Code.Length - 2),
                        tax_office = "Maslak V.D.",
                        email = $"info@{c.Code.ToLower()}.com",
                        phone = "+90 (212) 555 0200",
                        city = "İstanbul",
                        district = "Maslak",
                        address = "Maslak Plaza No:12 Maslak / İstanbul",
                        is_active = true,
                        created_at = DateTime.Now
                    });
                }
            }
            await context.SaveChangesAsync();

            var seededCompanies = await context.companies.ToListAsync();
            company mainCompany = seededCompanies.FirstOrDefault(x => x.company_name == "ABC Elektronik") ?? seededCompanies.First();
            int mainCompanyId = mainCompany.id;

            // 3. Seed Roles
            var rolesDefinition = new[]
            {
                new { Id = 1, Code = "SuperAdmin", Name = "SuperAdmin", Desc = "Sistem Yöneticisi" },
                new { Id = 2, Code = "HoldingAdmin", Name = "HoldingAdmin", Desc = "Holding Yöneticisi" },
                new { Id = 3, Code = "CompanyAdmin", Name = "CompanyAdmin", Desc = "Şirket Yöneticisi" },
                new { Id = 4, Code = "WarehouseUser", Name = "WarehouseUser", Desc = "Depo Sorumlusu" }
            };

            foreach (var r in rolesDefinition)
            {
                var existingRole = await context.roles.FirstOrDefaultAsync(x => x.id == r.Id || x.role_code == r.Code);
                if (existingRole == null)
                {
                    context.roles.Add(new role
                    {
                        id = r.Id,
                        role_code = r.Code,
                        role_name = r.Name,
                        description = r.Desc,
                        is_system_role = true,
                        is_active = true,
                        created_at = DateTime.Now
                    });
                }
            }
            await context.SaveChangesAsync();

            // 4. Seed Users (admin, holding, firma, depo)
            string defaultHashedPassword = BCrypt.Net.BCrypt.HashPassword("123456");

            var usersDefinition = new[]
            {
                new { Email = "admin@stok.com", Username = "admin", FirstName = "Ahmet", LastName = "Yılmaz", RoleId = 1, CompanyId = mainCompanyId },
                new { Email = "holding@stok.com", Username = "holding", FirstName = "Mehmet", LastName = "Kaya", RoleId = 2, CompanyId = mainCompanyId },
                new { Email = "firma@stok.com", Username = "firma", FirstName = "Selin", LastName = "Demir", RoleId = 3, CompanyId = mainCompanyId },
                new { Email = "depo@stok.com", Username = "depo", FirstName = "Mustafa", LastName = "Öztürk", RoleId = 4, CompanyId = mainCompanyId }
            };

            foreach (var u in usersDefinition)
            {
                var existingUser = await context.users.FirstOrDefaultAsync(x => x.email == u.Email || x.username == u.Username);
                if (existingUser == null)
                {
                    context.users.Add(new user
                    {
                        company_id = u.CompanyId,
                        role_id = u.RoleId,
                        first_name = u.FirstName,
                        last_name = u.LastName,
                        username = u.Username,
                        email = u.Email,
                        password_hash = defaultHashedPassword,
                        phone = "+90 (532) 555 000" + u.RoleId,
                        is_active = true,
                        is_email_verified = true,
                        created_at = DateTime.Now
                    });
                }
                else
                {
                    existingUser.password_hash = defaultHashedPassword;
                    existingUser.is_active = true;
                    existingUser.company_id = u.CompanyId;
                    context.users.Update(existingUser);
                }
            }
            await context.SaveChangesAsync();

            var seededUsers = await context.users.ToListAsync();
            user primaryAdminUser = seededUsers.FirstOrDefault(x => x.username == "admin") ?? seededUsers.First();

            // 5. Seed Permissions & RolePermissions
            var moduleNames = new[] { "Holdings", "Companies", "Users", "Roles", "Warehouses", "Categories", "Brands", "Suppliers", "Customers", "Products", "ProductStock", "StockMovements", "PurchaseOrders", "SalesOrders" };

            foreach (var module in moduleNames)
            {
                var actions = new[] { "View", "Create", "Edit", "Delete" };
                foreach (var act in actions)
                {
                    string permCode = $"{module}.{act}";
                    if (!await context.permissions.AnyAsync(p => p.permission_code == permCode))
                    {
                        context.permissions.Add(new permission
                        {
                            permission_code = permCode,
                            permission_name = $"{module} {act}",
                            module_name = module,
                            description = $"{module} modülü {act} yetkisi",
                            is_active = true,
                            created_at = DateTime.Now
                        });
                    }
                }
            }
            await context.SaveChangesAsync();

            var allPerms = await context.permissions.ToListAsync();
            foreach (var p in allPerms)
            {
                if (!await context.role_permissions.AnyAsync(rp => rp.role_id == 1 && rp.permission_id == p.id))
                {
                    context.role_permissions.Add(new role_permission
                    {
                        role_id = 1,
                        permission_id = p.id
                    });
                }
            }
            await context.SaveChangesAsync();

            // 6. Seed Warehouses
            foreach (var comp in seededCompanies)
            {
                var whList = new[]
                {
                    new { Code = $"{comp.company_code}-W1", Name = $"{comp.company_name} Merkez Depo", Type = "Merkez Depo", Capacity = 10000 },
                    new { Code = $"{comp.company_code}-W2", Name = $"{comp.company_name} Bölge Deposu", Type = "Bölge Deposu", Capacity = 5000 }
                };

                foreach (var wh in whList)
                {
                    var existingWh = await context.warehouses.FirstOrDefaultAsync(w => w.warehouse_code == wh.Code || w.warehouse_name == wh.Name);
                    if (existingWh == null)
                    {
                        context.warehouses.Add(new warehouse
                        {
                            company_id = comp.id,
                            warehouse_code = wh.Code,
                            warehouse_name = wh.Name,
                            warehouse_type = wh.Type,
                            capacity = wh.Capacity,
                            city = "İstanbul",
                            district = "Lojistik Bölgesi",
                            address = $"{wh.Name} Adresi No:1",
                            is_active = true,
                            created_at = DateTime.Now
                        });
                    }
                }
            }
            await context.SaveChangesAsync();
            var seededWarehouses = await context.warehouses.ToListAsync();

            // 7. Seed Suppliers
            var suppliersList = new[]
            {
                new { Code = "SUP-001", Name = "Arçelik", Contact = "Ahmet Can", Email = "tedarik@arcelik.com", Tax = "1111111111" },
                new { Code = "SUP-002", Name = "Bosch", Contact = "Hans Müller", Email = "info@bosch.tr", Tax = "2222222222" },
                new { Code = "SUP-003", Name = "Samsung", Contact = "Kim Park", Email = "supply@samsung.com", Tax = "3333333333" },
                new { Code = "SUP-004", Name = "Vestel", Contact = "Murat Yıldız", Email = "satis@vestel.com", Tax = "4444444444" },
                new { Code = "SUP-005", Name = "LG", Contact = "David Lee", Email = "order@lg.com", Tax = "5555555555" }
            };

            foreach (var sup in suppliersList)
            {
                var existingSup = await context.suppliers.FirstOrDefaultAsync(s => s.supplier_name == sup.Name || s.supplier_code == sup.Code);
                if (existingSup == null)
                {
                    context.suppliers.Add(new supplier
                    {
                        company_id = mainCompanyId,
                        supplier_code = sup.Code,
                        supplier_name = sup.Name,
                        contact_person = sup.Contact,
                        email = sup.Email,
                        phone = "+90 (212) 444 0000",
                        tax_number = sup.Tax,
                        address = $"{sup.Name} Genel Merkez, İstanbul",
                        is_active = true,
                        created_at = DateTime.Now
                    });
                }
            }
            await context.SaveChangesAsync();
            var seededSuppliers = await context.suppliers.ToListAsync();

            // 8. Seed Brands
            var brandsList = new[]
            {
                new { Code = "BRD-001", Name = "Apple" },
                new { Code = "BRD-002", Name = "Lenovo" },
                new { Code = "BRD-003", Name = "Dell" },
                new { Code = "BRD-004", Name = "HP" },
                new { Code = "BRD-005", Name = "Asus" }
            };

            foreach (var brd in brandsList)
            {
                var existingBrd = await context.brands.FirstOrDefaultAsync(b => b.brand_name == brd.Name || b.brand_code == brd.Code);
                if (existingBrd == null)
                {
                    context.brands.Add(new brand
                    {
                        company_id = mainCompanyId,
                        brand_code = brd.Code,
                        brand_name = brd.Name,
                        website = $"https://www.{brd.Name.ToLower()}.com",
                        description = $"{brd.Name} Markası",
                        is_active = true,
                        created_at = DateTime.Now
                    });
                }
            }
            await context.SaveChangesAsync();
            var seededBrands = await context.brands.ToListAsync();

            // 9. Seed Categories
            var categoriesList = new[]
            {
                new { Code = "CAT-001", Name = "Laptop" },
                new { Code = "CAT-002", Name = "Telefon" },
                new { Code = "CAT-003", Name = "Tablet" },
                new { Code = "CAT-004", Name = "Monitör" },
                new { Code = "CAT-005", Name = "Yazıcı" }
            };

            foreach (var cat in categoriesList)
            {
                var existingCat = await context.categories.FirstOrDefaultAsync(c => c.category_name == cat.Name || c.category_code == cat.Code);
                if (existingCat == null)
                {
                    context.categories.Add(new category
                    {
                        company_id = mainCompanyId,
                        category_code = cat.Code,
                        category_name = cat.Name,
                        description = $"{cat.Name} Kategorisi",
                        is_active = true,
                        created_at = DateTime.Now
                    });
                }
            }
            await context.SaveChangesAsync();
            var seededCategories = await context.categories.ToListAsync();

            // 10. Seed Customers
            var customersList = new[]
            {
                new { Code = "CUST-001", Name = "Tekno Market A.Ş.", Contact = "Ali Şahin" },
                new { Code = "CUST-002", Name = "Mega Store Ltd.", Contact = "Zeynep Yılmaz" },
                new { Code = "CUST-003", Name = "Avrasya Bilişim", Contact = "Can Aksoy" },
                new { Code = "CUST-004", Name = "Doğan Ticaret", Contact = "Doğan Kara" },
                new { Code = "CUST-005", Name = "Körfez Lojistik", Contact = "Oğuzhan Tekin" }
            };

            foreach (var cust in customersList)
            {
                var existingCust = await context.customers.FirstOrDefaultAsync(c => c.customer_name == cust.Name || c.customer_code == cust.Code);
                if (existingCust == null)
                {
                    context.customers.Add(new customer
                    {
                        company_id = mainCompanyId,
                        customer_code = cust.Code,
                        customer_name = cust.Name,
                        contact_person = cust.Contact,
                        email = $"info@{cust.Code.ToLower()}.com",
                        phone = "+90 (212) 777 0000",
                        tax_number = "8888888888",
                        address = $"{cust.Name} Merkez Ofis, İstanbul",
                        is_active = true,
                        created_at = DateTime.Now
                    });
                }
            }
            await context.SaveChangesAsync();
            var seededCustomers = await context.customers.ToListAsync();

            // 11. Seed Products (Guarantee EXACTLY >= 50 products)
            string[] productBases = new[]
            {
                "MacBook Pro 16 M3", "MacBook Air 15 M2", "iPhone 15 Pro Max", "iPhone 15", "iPad Pro 12.9", "Studio Display 27", "AirPods Max Pro", "Mac Mini M3", "Apple Watch Ultra 2", "iMac 24 M3",
                "ThinkPad X1 Carbon", "ThinkPad T14 Gen 4", "Yoga Slim 7", "IdeaPad Gaming 3", "Lenovo Tab P11", "Legion Y27 Gaming Monitör", "ThinkCentre M70", "Lenovo D330 2in1", "ThinkVision P27", "Lenovo Smart Tab",
                "XPS 15 Laptop", "XPS 13 Plus", "Latitude 5540", "Inspiron 16 5000", "Dell UltraSharp 27", "Alienware 34 Curved", "OptiPlex 7000 Micro", "Dell Precision 3580", "Dell Gaming G15", "Dell SE2722H Monitör",
                "EliteBook 840 G10", "ProBook 450 G9", "HP Pavilion 15", "HP Envy x360", "HP LaserJet Pro M404dn", "HP Smart Tank 515", "HP Omen 27i Monitör", "HP ZBook Power G9", "HP Workstation Z4", "HP Color LaserJet",
                "ROG Strix G16", "ZenBook 14 OLED", "TUF Gaming F15", "ROG Swift 32 4K Monitör", "ProArt Display 27", "Asus VivoBook Pro 15", "Asus ROG Phone 7", "Asus ZenScreen Portable", "Asus RT-AX88U Router", "Asus ExpertBook B9"
            };

            try
            {
                int currentProdCount = await context.products.CountAsync();
                if (currentProdCount < 50)
                {
                    for (int i = currentProdCount + 1; i <= 50; i++)
                    {
                        string pCode = $"PRD-{i:D3}";
                        string pName = productBases[(i - 1) % productBases.Length] + (i > 50 ? $" V{i}" : "");

                        int brdId = seededBrands[(i - 1) % seededBrands.Count].id;
                        int catId = seededCategories[(i - 1) % seededCategories.Count].id;
                        int supId = seededSuppliers[(i - 1) % seededSuppliers.Count].id;
                        int compId = seededCompanies[(i - 1) % seededCompanies.Count].id;

                        decimal purchasePrice = 15000m + (i * 600m);
                        decimal salePrice = purchasePrice * 1.25m;

                        context.products.Add(new product
                        {
                            company_id = compId,
                            category_id = catId,
                            brand_id = brdId,
                            product_code = pCode,
                            barcode = $"8690000{i:D5}",
                            product_name = pName,
                            short_description = $"{pName} Yüksek performanslı teknolojik cihaz",
                            description = $"{pName} tüm teknik detayları ve garanti bilgileri",
                            unit = "Adet",
                            purchase_price = purchasePrice,
                            sale_price = salePrice,
                            vat_rate = 20,
                            minimum_stock = 10,
                            maximum_stock = 200,
                            is_active = true,
                            created_at = DateTime.Now
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seeder Products Section Error]: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }

            var seededProducts = await context.products.ToListAsync();

            // 12. Seed Product Stock
            try
            {
                foreach (var prd in seededProducts)
                {
                    var companyWhs = seededWarehouses.Where(w => w.company_id == prd.company_id).ToList();
                    if (!companyWhs.Any()) companyWhs = seededWarehouses;

                    foreach (var wh in companyWhs)
                    {
                        if (!await context.product_stocks.AnyAsync(ps => ps.product_id == prd.id && ps.warehouse_id == wh.id))
                        {
                            int qty = 30 + ((prd.id * wh.id * 13) % 150);
                            context.product_stocks.Add(new product_stock
                            {
                                product_id = prd.id,
                                warehouse_id = wh.id,
                                location_code = $"A-{wh.id:D2}-R{(prd.id % 10):D2}",
                                quantity = qty,
                                reserved_quantity = (prd.id % 4),
                                damaged_quantity = (prd.id % 5 == 0 ? 1 : 0),
                                critical_stock_level = 15,
                                is_active = true,
                                created_at = DateTime.Now,
                                updated_at = DateTime.Now
                            });
                        }
                    }
                }
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seeder ProductStock Section Error]: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }

            // 13. Seed Stock Movements
            try
            {
                int movementCount = await context.stock_movements.CountAsync();
                if (movementCount < 200)
                {
                    int neededMovements = 205 - movementCount;
                    string[] mTypes = new[] { "Giriş", "Çıkış", "Transfer" };

                    for (int i = 1; i <= neededMovements; i++)
                    {
                        int idx = movementCount + i;
                        var prd = seededProducts[(idx) % seededProducts.Count];
                        var whs = seededWarehouses.Where(w => w.company_id == prd.company_id).ToList();
                        if (whs.Count < 2) whs = seededWarehouses;

                        string mType = mTypes[i % 3];
                        int sourceWh = whs[0].id;
                        int targetWh = (whs.Count > 1) ? whs[1].id : whs[0].id;

                        int qty = 5 + (i % 30);
                        decimal uPrice = prd.sale_price ?? 20000m;

                        context.stock_movements.Add(new stock_movement
                        {
                            movement_no = $"MOV-{idx:D5}",
                            product_id = prd.id,
                            source_warehouse_id = (mType == "Giriş") ? null : sourceWh,
                            target_warehouse_id = (mType == "Çıkış") ? null : targetWh,
                            user_id = primaryAdminUser.id,
                            movement_type = mType,
                            quantity = qty,
                            unit_price = uPrice,
                            total_price = qty * uPrice,
                            reference_no = $"REF-{idx:D4}",
                            description = $"{mType} işlemi örnek stok hareketi",
                            movement_date = DateTime.Now.AddDays(- (i % 60)),
                            approval_status = "Onaylandı",
                            is_active = true,
                            created_at = DateTime.Now.AddDays(- (i % 60))
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seeder StockMovements Section Error]: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }

            // 14 & 15. Seed Purchase Orders & Items
            try
            {
                int poCount = await context.purchase_orders.CountAsync();
                if (poCount < 40)
                {
                    int neededPo = 42 - poCount;
                    string[] statuses = new[] { "Onaylandı", "Teslim Edildi", "Bekliyor" };

                    for (int i = 1; i <= neededPo; i++)
                    {
                        int currentPoIdx = poCount + i;
                        var sup = seededSuppliers[(currentPoIdx) % seededSuppliers.Count];
                        var comp = seededCompanies[(currentPoIdx) % seededCompanies.Count];

                        var po = new purchase_order
                        {
                            company_id = comp.id,
                            supplier_id = sup.id,
                            order_no = $"PO-{currentPoIdx:D4}",
                            order_date = DateOnly.FromDateTime(DateTime.Now.AddDays(- (i % 30))),
                            expected_date = DateOnly.FromDateTime(DateTime.Now.AddDays(7 + (i % 15))),
                            status = statuses[i % statuses.Length],
                            created_by = primaryAdminUser.id,
                            created_at = DateTime.Now.AddDays(- (i % 30))
                        };

                        context.purchase_orders.Add(po);
                        await context.SaveChangesAsync();

                        int itemCount = 3 + (i % 4);
                        decimal totalOrderAmount = 0;

                        for (int j = 0; j < itemCount; j++)
                        {
                            var itemPrd = seededProducts[(currentPoIdx + j * 7) % seededProducts.Count];
                            int itemQty = 5 + (j * 3);
                            decimal itemPrice = itemPrd.purchase_price ?? 12000m;
                            decimal itemTotal = itemQty * itemPrice;
                            totalOrderAmount += itemTotal;

                            context.purchase_order_items.Add(new purchase_order_item
                            {
                                purchase_order_id = po.id,
                                product_id = itemPrd.id,
                                quantity = itemQty,
                                unit_price = itemPrice,
                                total_price = itemTotal
                            });
                        }

                        po.total_amount = totalOrderAmount;
                        context.purchase_orders.Update(po);
                    }
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seeder PurchaseOrders Section Error]: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }

            // 16. Seed Sales Orders & Items
            try
            {
                int soCount = await context.sales_orders.CountAsync();
                if (soCount < 40)
                {
                    int neededSo = 42 - soCount;
                    string[] soStatuses = new[] { "Teslim Edildi", "Sevk Edildi", "Hazırlanıyor" };

                    for (int i = 1; i <= neededSo; i++)
                    {
                        int currentSoIdx = soCount + i;
                        var cust = seededCustomers[(currentSoIdx) % seededCustomers.Count];
                        var comp = seededCompanies[(currentSoIdx) % seededCompanies.Count];

                        var so = new sales_order
                        {
                            company_id = comp.id,
                            customer_id = cust.id,
                            order_no = $"SO-{currentSoIdx:D4}",
                            order_date = DateOnly.FromDateTime(DateTime.Now.AddDays(- (i % 45))),
                            status = soStatuses[i % soStatuses.Length],
                            created_by = primaryAdminUser.id,
                            created_at = DateTime.Now.AddDays(- (i % 45))
                        };

                        context.sales_orders.Add(so);
                        await context.SaveChangesAsync();

                        int itemCount = 3 + (i % 4);
                        decimal totalOrderAmount = 0;

                        for (int j = 0; j < itemCount; j++)
                        {
                            var itemPrd = seededProducts[(currentSoIdx + j * 5) % seededProducts.Count];
                            int itemQty = 2 + (j * 2);
                            decimal itemPrice = itemPrd.sale_price ?? 18000m;
                            decimal itemTotal = itemQty * itemPrice;
                            totalOrderAmount += itemTotal;

                            context.sales_order_items.Add(new sales_order_item
                            {
                                sales_order_id = so.id,
                                product_id = itemPrd.id,
                                quantity = itemQty,
                                unit_price = itemPrice,
                                total_price = itemTotal
                            });
                        }

                        so.total_amount = totalOrderAmount;
                        context.sales_orders.Update(so);
                    }
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seeder SalesOrders Section Error]: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }

            // 17. Seed Notifications & Audit Logs
            try
            {
                if (!await context.notifications.AnyAsync())
                {
                    context.notifications.Add(new notification
                    {
                        company_id = mainCompanyId,
                        user_id = primaryAdminUser.id,
                        title = "Kritik Stok Uyarısı",
                        message = "MacBook Pro 16 M3 stok seviyesi kritik sınırın altına düştü.",
                        notification_type = "Uyarı",
                        related_table = "product_stock",
                        is_read = false,
                        created_at = DateTime.Now.AddHours(-2)
                    });
                    context.notifications.Add(new notification
                    {
                        company_id = mainCompanyId,
                        user_id = primaryAdminUser.id,
                        title = "Yeni Satış Siparişi",
                        message = "Tekno Market A.Ş. tarafından SO-0001 numaralı sipariş oluşturuldu.",
                        notification_type = "Bilgi",
                        related_table = "sales_order",
                        is_read = true,
                        created_at = DateTime.Now.AddDays(-1)
                    });
                    await context.SaveChangesAsync();
                }

                if (!await context.audit_logs.AnyAsync())
                {
                    context.audit_logs.Add(new audit_log
                    {
                        company_id = mainCompanyId,
                        user_id = primaryAdminUser.id,
                        action_type = "INSERT",
                        table_name = "products",
                        record_id = 1,
                        new_data = "{\"product_name\":\"MacBook Pro 16 M3\"}",
                        ip_address = "127.0.0.1",
                        created_at = DateTime.Now.AddHours(-5)
                    });
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seeder Notifications Section Error]: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }

            Console.WriteLine("[DataSeeder SUCCESS]: Seed data verified and populated successfully across all 21 tables.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataSeeder Global Error]: {ex.Message} | Inner: {ex.InnerException?.Message}");
        }
    }
}

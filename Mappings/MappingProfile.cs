using AutoMapper;
using StokTakibi.API.DTOs.Company;
using StokTakibi.API.Models;
using StokTakibi.API.DTOs.User;
using StokTakibi.API.DTOs.Category;
using StokTakibi.API.DTOs.Brand;
using StokTakibi.API.DTOs.Supplier;
using StokTakibi.API.DTOs.Customer;
using StokTakibi.API.DTOs.Warehouse;
using StokTakibi.API.DTOs.Product;
using StokTakibi.API.DTOs.ProductStock;
using StokTakibi.API.DTOs.StockMovement;
using StokTakibi.API.DTOs.PurchaseOrder;
using StokTakibi.API.DTOs.SalesOrder;
using StokTakibi.API.DTOs.Role;
using StokTakibi.API.DTOs.Permission;
using StokTakibi.API.DTOs.Notification;
using StokTakibi.API.DTOs.AuditLog;

namespace StokTakibi.API.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // --- AuditLog Mappings ---
        CreateMap<audit_log, AuditLogDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.company != null ? s.company.company_name : null))
            .ForMember(d => d.UserId, o => o.MapFrom(s => s.user_id))
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.user != null ? (s.user.first_name + " " + s.user.last_name) : null))
            .ForMember(d => d.ActionType, o => o.MapFrom(s => s.action_type))
            .ForMember(d => d.TableName, o => o.MapFrom(s => s.table_name))
            .ForMember(d => d.RecordId, o => o.MapFrom(s => s.record_id))
            .ForMember(d => d.OldData, o => o.MapFrom(s => s.old_data))
            .ForMember(d => d.NewData, o => o.MapFrom(s => s.new_data))
            .ForMember(d => d.IpAddress, o => o.MapFrom(s => s.ip_address))
            .ForMember(d => d.UserAgent, o => o.MapFrom(s => s.user_agent))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.created_at));

        // --- Notification Mappings ---
        CreateMap<notification, NotificationDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.company != null ? s.company.company_name : null))
            .ForMember(d => d.UserId, o => o.MapFrom(s => s.user_id))
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.user != null ? (s.user.first_name + " " + s.user.last_name) : null))
            .ForMember(d => d.Title, o => o.MapFrom(s => s.title))
            .ForMember(d => d.Message, o => o.MapFrom(s => s.message))
            .ForMember(d => d.NotificationType, o => o.MapFrom(s => s.notification_type))
            .ForMember(d => d.RelatedTable, o => o.MapFrom(s => s.related_table))
            .ForMember(d => d.RelatedId, o => o.MapFrom(s => s.related_id))
            .ForMember(d => d.IsRead, o => o.MapFrom(s => s.is_read))
            .ForMember(d => d.ReadAt, o => o.MapFrom(s => s.read_at))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.created_at));

        CreateMap<CreateNotificationDto, notification>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.user_id, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.title, o => o.MapFrom(s => s.Title))
            .ForMember(d => d.message, o => o.MapFrom(s => s.Message))
            .ForMember(d => d.notification_type, o => o.MapFrom(s => s.NotificationType))
            .ForMember(d => d.related_table, o => o.MapFrom(s => s.RelatedTable))
            .ForMember(d => d.related_id, o => o.MapFrom(s => s.RelatedId));

        CreateMap<UpdateNotificationDto, notification>()
            .ForMember(d => d.title, o => o.MapFrom(s => s.Title))
            .ForMember(d => d.message, o => o.MapFrom(s => s.Message))
            .ForMember(d => d.notification_type, o => o.MapFrom(s => s.NotificationType))
            .ForMember(d => d.is_read, o => o.MapFrom(s => s.IsRead));

        // --- Permission Mappings ---
        CreateMap<permission, PermissionDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.PermissionCode, o => o.MapFrom(s => s.permission_code))
            .ForMember(d => d.PermissionName, o => o.MapFrom(s => s.permission_name))
            .ForMember(d => d.ModuleName, o => o.MapFrom(s => s.module_name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.description))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.created_at));

        CreateMap<CreatePermissionDto, permission>()
            .ForMember(d => d.permission_code, o => o.MapFrom(s => s.PermissionCode))
            .ForMember(d => d.permission_name, o => o.MapFrom(s => s.PermissionName))
            .ForMember(d => d.module_name, o => o.MapFrom(s => s.ModuleName))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdatePermissionDto, permission>()
            .ForMember(d => d.permission_code, o => o.MapFrom(s => s.PermissionCode))
            .ForMember(d => d.permission_name, o => o.MapFrom(s => s.PermissionName))
            .ForMember(d => d.module_name, o => o.MapFrom(s => s.ModuleName))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- Role Mappings ---
        CreateMap<role, RoleDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.RoleCode, o => o.MapFrom(s => s.role_code))
            .ForMember(d => d.RoleName, o => o.MapFrom(s => s.role_name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.description))
            .ForMember(d => d.IsSystemRole, o => o.MapFrom(s => s.is_system_role))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.created_at))
            .ForMember(d => d.UserCount, o => o.MapFrom(s => s.users.Count));

        CreateMap<CreateRoleDto, role>()
            .ForMember(d => d.role_code, o => o.MapFrom(s => s.RoleCode))
            .ForMember(d => d.role_name, o => o.MapFrom(s => s.RoleName))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.is_system_role, o => o.MapFrom(s => s.IsSystemRole))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateRoleDto, role>()
            .ForMember(d => d.role_code, o => o.MapFrom(s => s.RoleCode))
            .ForMember(d => d.role_name, o => o.MapFrom(s => s.RoleName))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- Company Mappings ---
        CreateMap<company, CompanyDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.HoldingId, o => o.MapFrom(s => s.holding_id))
            .ForMember(d => d.CompanyCode, o => o.MapFrom(s => s.company_code))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.company_name))
            .ForMember(d => d.CompanyType, o => o.MapFrom(s => s.company_type))
            .ForMember(d => d.TaxNumber, o => o.MapFrom(s => s.tax_number))
            .ForMember(d => d.TaxOffice, o => o.MapFrom(s => s.tax_office))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.phone))
            .ForMember(d => d.City, o => o.MapFrom(s => s.city))
            .ForMember(d => d.District, o => o.MapFrom(s => s.district))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.address))
            .ForMember(d => d.Logo, o => o.MapFrom(s => s.logo))
            .ForMember(d => d.EmployeeCount, o => o.MapFrom(s => s.employee_count))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active));

        CreateMap<CreateCompanyDto, company>()
            .ForMember(d => d.holding_id, o => o.MapFrom(s => s.HoldingId))
            .ForMember(d => d.company_code, o => o.MapFrom(s => s.CompanyCode))
            .ForMember(d => d.company_name, o => o.MapFrom(s => s.CompanyName))
            .ForMember(d => d.company_type, o => o.MapFrom(s => s.CompanyType))
            .ForMember(d => d.tax_number, o => o.MapFrom(s => s.TaxNumber))
            .ForMember(d => d.tax_office, o => o.MapFrom(s => s.TaxOffice))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.city, o => o.MapFrom(s => s.City))
            .ForMember(d => d.district, o => o.MapFrom(s => s.District))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.logo, o => o.MapFrom(s => s.Logo))
            .ForMember(d => d.employee_count, o => o.MapFrom(s => s.EmployeeCount))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateCompanyDto, company>()
            .ForMember(d => d.holding_id, o => o.MapFrom(s => s.HoldingId))
            .ForMember(d => d.company_code, o => o.MapFrom(s => s.CompanyCode))
            .ForMember(d => d.company_name, o => o.MapFrom(s => s.CompanyName))
            .ForMember(d => d.company_type, o => o.MapFrom(s => s.CompanyType))
            .ForMember(d => d.tax_number, o => o.MapFrom(s => s.TaxNumber))
            .ForMember(d => d.tax_office, o => o.MapFrom(s => s.TaxOffice))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.city, o => o.MapFrom(s => s.City))
            .ForMember(d => d.district, o => o.MapFrom(s => s.District))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.logo, o => o.MapFrom(s => s.Logo))
            .ForMember(d => d.employee_count, o => o.MapFrom(s => s.EmployeeCount))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- User Mappings ---
        CreateMap<user, UserDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.RoleId, o => o.MapFrom(s => s.role_id))
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.first_name))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.last_name))
            .ForMember(d => d.Username, o => o.MapFrom(s => s.username))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.phone))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active));

        CreateMap<CreateUserDto, user>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.role_id, o => o.MapFrom(s => s.RoleId))
            .ForMember(d => d.first_name, o => o.MapFrom(s => s.FirstName))
            .ForMember(d => d.last_name, o => o.MapFrom(s => s.LastName))
            .ForMember(d => d.username, o => o.MapFrom(s => s.Username))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateUserDto, user>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.role_id, o => o.MapFrom(s => s.RoleId))
            .ForMember(d => d.first_name, o => o.MapFrom(s => s.FirstName))
            .ForMember(d => d.last_name, o => o.MapFrom(s => s.LastName))
            .ForMember(d => d.username, o => o.MapFrom(s => s.Username))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- Category Mappings ---
        CreateMap<category, CategoryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.ParentCategoryId, o => o.MapFrom(s => s.parent_category_id))
            .ForMember(d => d.CategoryCode, o => o.MapFrom(s => s.category_code))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.category_name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.description))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.image_url))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active));

        CreateMap<CreateCategoryDto, category>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.parent_category_id, o => o.MapFrom(s => s.ParentCategoryId))
            .ForMember(d => d.category_code, o => o.MapFrom(s => s.CategoryCode))
            .ForMember(d => d.category_name, o => o.MapFrom(s => s.CategoryName))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.image_url, o => o.MapFrom(s => s.ImageUrl))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateCategoryDto, category>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.parent_category_id, o => o.MapFrom(s => s.ParentCategoryId))
            .ForMember(d => d.category_code, o => o.MapFrom(s => s.CategoryCode))
            .ForMember(d => d.category_name, o => o.MapFrom(s => s.CategoryName))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.image_url, o => o.MapFrom(s => s.ImageUrl))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- Supplier Mappings ---
        CreateMap<supplier, SupplierDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.SupplierCode, o => o.MapFrom(s => s.supplier_code))
            .ForMember(d => d.SupplierName, o => o.MapFrom(s => s.supplier_name))
            .ForMember(d => d.ContactPerson, o => o.MapFrom(s => s.contact_person))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.phone))
            .ForMember(d => d.TaxNumber, o => o.MapFrom(s => s.tax_number))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.address))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active));

        CreateMap<CreateSupplierDto, supplier>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.supplier_code, o => o.MapFrom(s => s.SupplierCode))
            .ForMember(d => d.supplier_name, o => o.MapFrom(s => s.SupplierName))
            .ForMember(d => d.contact_person, o => o.MapFrom(s => s.ContactPerson))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.tax_number, o => o.MapFrom(s => s.TaxNumber))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateSupplierDto, supplier>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.supplier_code, o => o.MapFrom(s => s.SupplierCode))
            .ForMember(d => d.supplier_name, o => o.MapFrom(s => s.SupplierName))
            .ForMember(d => d.contact_person, o => o.MapFrom(s => s.ContactPerson))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.tax_number, o => o.MapFrom(s => s.TaxNumber))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- Customer Mappings ---
        CreateMap<customer, CustomerDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.CustomerCode, o => o.MapFrom(s => s.customer_code))
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.customer_name))
            .ForMember(d => d.ContactPerson, o => o.MapFrom(s => s.contact_person))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.phone))
            .ForMember(d => d.TaxNumber, o => o.MapFrom(s => s.tax_number))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.address))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active));

        CreateMap<CreateCustomerDto, customer>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.customer_code, o => o.MapFrom(s => s.CustomerCode))
            .ForMember(d => d.customer_name, o => o.MapFrom(s => s.CustomerName))
            .ForMember(d => d.contact_person, o => o.MapFrom(s => s.ContactPerson))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.tax_number, o => o.MapFrom(s => s.TaxNumber))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateCustomerDto, customer>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.customer_code, o => o.MapFrom(s => s.CustomerCode))
            .ForMember(d => d.customer_name, o => o.MapFrom(s => s.CustomerName))
            .ForMember(d => d.contact_person, o => o.MapFrom(s => s.ContactPerson))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.tax_number, o => o.MapFrom(s => s.TaxNumber))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- Warehouse Mappings ---
        CreateMap<warehouse, WarehouseDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.WarehouseCode, o => o.MapFrom(s => s.warehouse_code))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.warehouse_name))
            .ForMember(d => d.WarehouseType, o => o.MapFrom(s => s.warehouse_type))
            .ForMember(d => d.Capacity, o => o.MapFrom(s => s.capacity))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.phone))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
            .ForMember(d => d.City, o => o.MapFrom(s => s.city))
            .ForMember(d => d.District, o => o.MapFrom(s => s.district))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.address))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.is_active));

        CreateMap<CreateWarehouseDto, warehouse>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.warehouse_code, o => o.MapFrom(s => s.WarehouseCode))
            .ForMember(d => d.warehouse_name, o => o.MapFrom(s => s.WarehouseName))
            .ForMember(d => d.warehouse_type, o => o.MapFrom(s => s.WarehouseType))
            .ForMember(d => d.capacity, o => o.MapFrom(s => s.Capacity))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.city, o => o.MapFrom(s => s.City))
            .ForMember(d => d.district, o => o.MapFrom(s => s.District))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateWarehouseDto, warehouse>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.warehouse_code, o => o.MapFrom(s => s.WarehouseCode))
            .ForMember(d => d.warehouse_name, o => o.MapFrom(s => s.WarehouseName))
            .ForMember(d => d.warehouse_type, o => o.MapFrom(s => s.WarehouseType))
            .ForMember(d => d.capacity, o => o.MapFrom(s => s.Capacity))
            .ForMember(d => d.phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.city, o => o.MapFrom(s => s.City))
            .ForMember(d => d.district, o => o.MapFrom(s => s.District))
            .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        // --- Brand Mappings ---
        CreateMap<brand, BrandDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.id))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.company_id))
            .ForMember(dest => dest.BrandCode, opt => opt.MapFrom(src => src.brand_code))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.brand_name))
            .ForMember(dest => dest.LogoUrl, opt => opt.MapFrom(src => src.logo_url))
            .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.website))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.email))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.phone))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.description))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.is_active));

        CreateMap<CreateBrandDto, brand>()
            .ForMember(dest => dest.company_id, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.brand_code, opt => opt.MapFrom(src => src.BrandCode))
            .ForMember(dest => dest.brand_name, opt => opt.MapFrom(src => src.BrandName))
            .ForMember(dest => dest.logo_url, opt => opt.MapFrom(src => src.LogoUrl))
            .ForMember(dest => dest.website, opt => opt.MapFrom(src => src.Website))
            .ForMember(dest => dest.email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.is_active, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<UpdateBrandDto, brand>()
            .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.company_id, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.brand_code, opt => opt.MapFrom(src => src.BrandCode))
            .ForMember(dest => dest.brand_name, opt => opt.MapFrom(src => src.BrandName))
            .ForMember(dest => dest.logo_url, opt => opt.MapFrom(src => src.LogoUrl))
            .ForMember(dest => dest.website, opt => opt.MapFrom(src => src.Website))
            .ForMember(dest => dest.email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.is_active, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<brand, UpdateBrandDto>();

        // --- Product Mappings ---
        CreateMap<product, ProductDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.id))
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.company_id))
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.category_id))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.category != null ? src.category.category_name : null))
            .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.brand_id))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.brand != null ? src.brand.brand_name : null))
            .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.product_code))
            .ForMember(dest => dest.Barcode, opt => opt.MapFrom(src => src.barcode))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.product_name))
            .ForMember(dest => dest.ShortDescription, opt => opt.MapFrom(src => src.short_description))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.description))
            .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.unit))
            .ForMember(dest => dest.PurchasePrice, opt => opt.MapFrom(src => src.purchase_price))
            .ForMember(dest => dest.SalePrice, opt => opt.MapFrom(src => src.sale_price))
            .ForMember(dest => dest.VatRate, opt => opt.MapFrom(src => src.vat_rate))
            .ForMember(dest => dest.MinimumStock, opt => opt.MapFrom(src => src.minimum_stock))
            .ForMember(dest => dest.MaximumStock, opt => opt.MapFrom(src => src.maximum_stock))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.image_url))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.is_active))
            .ForMember(dest => dest.CurrentStock, opt => opt.MapFrom(src => src.product_stocks.Sum(x => x.quantity)));

        CreateMap<CreateProductDto, product>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.category_id, o => o.MapFrom(s => s.CategoryId))
            .ForMember(d => d.brand_id, o => o.MapFrom(s => s.BrandId))
            .ForMember(d => d.product_code, o => o.MapFrom(s => s.ProductCode))
            .ForMember(d => d.barcode, o => o.MapFrom(s => s.Barcode))
            .ForMember(d => d.product_name, o => o.MapFrom(s => s.ProductName))
            .ForMember(d => d.short_description, o => o.MapFrom(s => s.ShortDescription))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.unit, o => o.MapFrom(s => s.Unit))
            .ForMember(d => d.purchase_price, o => o.MapFrom(s => s.PurchasePrice))
            .ForMember(d => d.sale_price, o => o.MapFrom(s => s.SalePrice))
            .ForMember(d => d.vat_rate, o => o.MapFrom(s => s.VatRate))
            .ForMember(d => d.minimum_stock, o => o.MapFrom(s => s.MinimumStock))
            .ForMember(d => d.maximum_stock, o => o.MapFrom(s => s.MaximumStock))
            .ForMember(d => d.image_url, o => o.MapFrom(s => s.ImageUrl))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<UpdateProductDto, product>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.category_id, o => o.MapFrom(s => s.CategoryId))
            .ForMember(d => d.brand_id, o => o.MapFrom(s => s.BrandId))
            .ForMember(d => d.product_code, o => o.MapFrom(s => s.ProductCode))
            .ForMember(d => d.barcode, o => o.MapFrom(s => s.Barcode))
            .ForMember(d => d.product_name, o => o.MapFrom(s => s.ProductName))
            .ForMember(d => d.short_description, o => o.MapFrom(s => s.ShortDescription))
            .ForMember(d => d.description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.unit, o => o.MapFrom(s => s.Unit))
            .ForMember(d => d.purchase_price, o => o.MapFrom(s => s.PurchasePrice))
            .ForMember(d => d.sale_price, o => o.MapFrom(s => s.SalePrice))
            .ForMember(d => d.vat_rate, o => o.MapFrom(s => s.VatRate))
            .ForMember(d => d.minimum_stock, o => o.MapFrom(s => s.MinimumStock))
            .ForMember(d => d.maximum_stock, o => o.MapFrom(s => s.MaximumStock))
            .ForMember(d => d.image_url, o => o.MapFrom(s => s.ImageUrl))
            .ForMember(d => d.is_active, o => o.MapFrom(s => s.IsActive));

        CreateMap<product, UpdateProductDto>();

        // --- Product Stock Mappings ---
        CreateMap<product_stock, ProductStockDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.product_id))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.product != null ? s.product.product_name : string.Empty))
            .ForMember(d => d.WarehouseId, o => o.MapFrom(s => s.warehouse_id))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.warehouse != null ? s.warehouse.warehouse_name : string.Empty))
            .ForMember(d => d.Quantity, o => o.MapFrom(s => (decimal)s.quantity))
            .ForMember(d => d.MinStock, o => o.MapFrom(s => (decimal)(s.critical_stock_level ?? 0)))
            .ForMember(d => d.MaxStock, o => o.MapFrom(s => s.product != null ? (decimal)s.product.maximum_stock : 0m))
            .ForMember(d => d.IsCritical, o => o.MapFrom(s => s.critical_stock_level != null && s.quantity <= s.critical_stock_level))
            .ForMember(d => d.UpdatedAt, o => o.MapFrom(s => s.updated_at));

        CreateMap<CreateProductStockDto, product_stock>().ReverseMap();
        CreateMap<UpdateProductStockDto, product_stock>().ReverseMap();

        // --- Stock Movement Mappings ---
        CreateMap<stock_movement, StockMovementDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.MovementNo, o => o.MapFrom(s => s.movement_no))
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.product_id))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.product != null ? s.product.product_name : null))
            .ForMember(d => d.SourceWarehouseId, o => o.MapFrom(s => s.source_warehouse_id))
            .ForMember(d => d.SourceWarehouseName, o => o.MapFrom(s => s.source_warehouse != null ? s.source_warehouse.warehouse_name : null))
            .ForMember(d => d.TargetWarehouseId, o => o.MapFrom(s => s.target_warehouse_id))
            .ForMember(d => d.TargetWarehouseName, o => o.MapFrom(s => s.target_warehouse != null ? s.target_warehouse.warehouse_name : null))
            .ForMember(d => d.UserId, o => o.MapFrom(s => s.user_id))
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.user != null ? (s.user.first_name + " " + s.user.last_name) : null))
            .ReverseMap();

        CreateMap<CreateStockMovementDto, stock_movement>().ReverseMap();
        CreateMap<UpdateStockMovementDto, stock_movement>().ReverseMap();

        // --- Purchase Order Mappings ---
        CreateMap<purchase_order_item, PurchaseOrderItemDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.PurchaseOrderId, o => o.MapFrom(s => s.purchase_order_id))
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.product_id))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.product != null ? s.product.product_name : string.Empty))
            .ForMember(d => d.ProductCode, o => o.MapFrom(s => s.product != null ? s.product.product_code : string.Empty))
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.quantity))
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.unit_price))
            .ForMember(d => d.TotalPrice, o => o.MapFrom(s => s.total_price));

        CreateMap<CreatePurchaseOrderItemDto, purchase_order_item>()
            .ForMember(d => d.product_id, o => o.MapFrom(s => s.ProductId))
            .ForMember(d => d.quantity, o => o.MapFrom(s => s.Quantity))
            .ForMember(d => d.unit_price, o => o.MapFrom(s => s.UnitPrice))
            .ForMember(d => d.total_price, o => o.MapFrom(s => s.TotalPrice));

        CreateMap<purchase_order, PurchaseOrderDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.company != null ? s.company.company_name : string.Empty))
            .ForMember(d => d.SupplierId, o => o.MapFrom(s => s.supplier_id))
            .ForMember(d => d.SupplierName, o => o.MapFrom(s => s.supplier != null ? s.supplier.supplier_name : string.Empty))
            .ForMember(d => d.OrderNo, o => o.MapFrom(s => s.order_no))
            .ForMember(d => d.OrderDate, o => o.MapFrom(s => s.order_date))
            .ForMember(d => d.ExpectedDate, o => o.MapFrom(s => s.expected_date))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.status))
            .ForMember(d => d.TotalAmount, o => o.MapFrom(s => s.total_amount))
            .ForMember(d => d.CreatedBy, o => o.MapFrom(s => s.created_by))
            .ForMember(d => d.CreatedByName, o => o.MapFrom(s => s.created_byNavigation != null 
                ? s.created_byNavigation.first_name + " " + s.created_byNavigation.last_name : null))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.created_at))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.purchase_order_items));

        CreateMap<CreatePurchaseOrderDto, purchase_order>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.supplier_id, o => o.MapFrom(s => s.SupplierId))
            .ForMember(d => d.order_no, o => o.MapFrom(s => s.OrderNo))
            .ForMember(d => d.order_date, o => o.MapFrom(s => s.OrderDate))
            .ForMember(d => d.expected_date, o => o.MapFrom(s => s.ExpectedDate))
            .ForMember(d => d.status, o => o.MapFrom(s => s.Status))
            .ForMember(d => d.total_amount, o => o.MapFrom(s => s.TotalAmount))
            .ForMember(d => d.created_by, o => o.MapFrom(s => s.CreatedBy))
            .ForMember(d => d.purchase_order_items, o => o.MapFrom(s => s.Items));

        CreateMap<UpdatePurchaseOrderDto, purchase_order>()
            .ForMember(d => d.expected_date, o => o.MapFrom(s => s.ExpectedDate))
            .ForMember(d => d.status, o => o.MapFrom(s => s.Status))
            .ForMember(d => d.total_amount, o => o.MapFrom(s => s.TotalAmount));

        // --- Sales Order Mappings ---
        CreateMap<sales_order_item, SalesOrderItemDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.SalesOrderId, o => o.MapFrom(s => s.sales_order_id))
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.product_id))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.product != null ? s.product.product_name : string.Empty))
            .ForMember(d => d.ProductCode, o => o.MapFrom(s => s.product != null ? s.product.product_code : string.Empty))
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.quantity))
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.unit_price))
            .ForMember(d => d.TotalPrice, o => o.MapFrom(s => s.total_price));

        CreateMap<CreateSalesOrderItemDto, sales_order_item>()
            .ForMember(d => d.product_id, o => o.MapFrom(s => s.ProductId))
            .ForMember(d => d.quantity, o => o.MapFrom(s => s.Quantity))
            .ForMember(d => d.unit_price, o => o.MapFrom(s => s.UnitPrice))
            .ForMember(d => d.total_price, o => o.MapFrom(s => s.TotalPrice));

        CreateMap<sales_order, SalesOrderDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.CompanyId, o => o.MapFrom(s => s.company_id))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.company != null ? s.company.company_name : string.Empty))
            .ForMember(d => d.CustomerId, o => o.MapFrom(s => s.customer_id))
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.customer != null ? s.customer.customer_name : string.Empty))
            .ForMember(d => d.OrderNo, o => o.MapFrom(s => s.order_no))
            .ForMember(d => d.OrderDate, o => o.MapFrom(s => s.order_date))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.status))
            .ForMember(d => d.TotalAmount, o => o.MapFrom(s => s.total_amount))
            .ForMember(d => d.CreatedBy, o => o.MapFrom(s => s.created_by))
            .ForMember(d => d.CreatedByName, o => o.MapFrom(s => s.created_byNavigation != null 
                ? s.created_byNavigation.first_name + " " + s.created_byNavigation.last_name : null))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.created_at))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.sales_order_items));

        CreateMap<CreateSalesOrderDto, sales_order>()
            .ForMember(d => d.company_id, o => o.MapFrom(s => s.CompanyId))
            .ForMember(d => d.customer_id, o => o.MapFrom(s => s.CustomerId))
            .ForMember(d => d.order_no, o => o.MapFrom(s => s.OrderNo))
            .ForMember(d => d.order_date, o => o.MapFrom(s => s.OrderDate))
            .ForMember(d => d.status, o => o.MapFrom(s => s.Status))
            .ForMember(d => d.total_amount, o => o.MapFrom(s => s.TotalAmount))
            .ForMember(d => d.created_by, o => o.MapFrom(s => s.CreatedBy))
            .ForMember(d => d.sales_order_items, o => o.MapFrom(s => s.Items));

        CreateMap<UpdateSalesOrderDto, sales_order>()
            .ForMember(d => d.order_date, o => o.MapFrom(s => s.OrderDate))
            .ForMember(d => d.status, o => o.MapFrom(s => s.Status))
            .ForMember(d => d.total_amount, o => o.MapFrom(s => s.TotalAmount));
    }
}
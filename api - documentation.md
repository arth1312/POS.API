# 🚀 POS System - Full API Documentation

This document covers all modules including Staff, Roles, Attendance, Category, Menus, MenuItems, Inventory, and Units.

**Base URL:** `http://localhost:5281/api`

---

## 👥 1. Staff & Roles
Manage your organization's staff and their permissions.

### Staff API (`StaffApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/StaffApi/GetStaff` | List all staff members |
| **POST** | `/StaffApi/AddStaff` | Create new staff |
| **PUT** | `/StaffApi/EditStaff` | Update staff details |
| **DELETE** | `/StaffApi/DeleteStaff/{publicId}` | Remove staff |

### Roles API (`RolesApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/RolesApi/GetRoles` | List all roles |
| **POST** | `/RolesApi/AddRoles` | Create new role |

---

## 📅 2. Attendance
Track staff daily attendance.

### Attendance API (`AttendanceApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/AttendanceApi/GetAttendance` | Get attendance logs |
| **POST** | `/AttendanceApi/AddAttendance` | Mark attendance |
| **DELETE** | `/AttendanceApi/DeleteAttendance/{publicId}` | Remove log |

---

## 📂 3. Category API (`CategoryApiController`)
Manage product categories like Pizza, Burger, etc.

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/CategoryApi/GetCategory` | Get list of categories |
| **POST** | `/CategoryApi/AddCategory` | Create new category |
| **PUT** | `/CategoryApi/EditCategory` | Update category |
| **DELETE** | `/CategoryApi/DeleteCategory/{publicId}` | Soft delete |

---

## 📜 4. Menus API (`MenusApiController`)
Manage menu groupings (e.g., Normal Menu, Special Deals).

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/MenusApi/GetMenus` | List all menu groups |
| **POST** | `/MenusApi/AddMenus` | Create new menu group |
| **PUT** | `/MenusApi/EditMenus` | Update menu group |
| **DELETE** | `/MenusApi/DeleteMenus/{publicId}` | Soft delete |

---

## 🍕 5. MenuItems API (`MenuItemsApiController`)
Manage individual food/product items.

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/MenuItemsApi/GetMenuItems` | List all food items |
| **POST** | `/MenuItemsApi/AddMenuItems` | Create new item |
| **PUT** | `/MenuItemsApi/EditMenuItems` | Update item |
| **DELETE** | `/MenuItemsApi/DeleteMenuItems/{publicId}` | Soft delete |

---

## 📦 6. Inventory API (`InventoryApiController`)
Manage stock, pricing, and product metadata.

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/InventoryApi/GetInventory` | List all inventory items |
| **GET** | `/InventoryApi/GetInventoryById/{publicID}` | Get single inventory item |
| **POST** | `/InventoryApi/AddInventory` | Create new inventory item (Multipart) |
| **PUT** | `/InventoryApi/EditInventory` | Update inventory item (Multipart) |
| **DELETE** | `/InventoryApi/DeleteInventory/{publicID}` | Soft delete |

---

## 📏 7. Units API (`UnitsApiController`)
Manage measurement units (e.g., Kg, Litre, Piece).

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/UnitsApi/GetUnits` | List all units |
| **GET** | `/UnitsApi/GetUnitsById/{publicID}` | Get single unit details |
| **POST** | `/UnitsApi/AddUnits` | Create new unit |
| **PUT** | `/UnitsApi/EditUnits` | Update unit details |
| **DELETE** | `/UnitsApi/DeleteUnits/{publicID}` | Soft delete |

---

## 🍽️ 8. Reservations, Floors & Tables
Manage floors, dining tables, guest profiles, dinner reservations, and deposit transactions.

### Floors API (`FloorMasterApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/FloorMasterApi/GetFloorMaster` | List floors with search and pagination |
| **GET** | `/FloorMasterApi/GetFloorMasterById/{publicId}` | Get details of a single floor |
| **POST** | `/FloorMasterApi/AddFloorMaster` | Create new floor |
| **PUT** | `/FloorMasterApi/EditFloorMaster` | Update floor details |
| **DELETE** | `/FloorMasterApi/DeleteFloorMaster/{publicId}` | Soft delete floor |

### Tables API (`TableMasterApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/TableMasterApi/GetTableMaster` | List tables with search and pagination |
| **GET** | `/TableMasterApi/GetTableMasterById/{publicId}` | Get details of a single table |
| **POST** | `/TableMasterApi/AddTableMaster` | Add new table to floor |
| **PUT** | `/TableMasterApi/EditTableMaster` | Update table details |
| **DELETE** | `/TableMasterApi/DeleteTableMaster/{publicId}` | Soft delete table |

### Customers API (`CustomerMasterApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/CustomerMasterApi/GetCustomerMaster` | List customer profiles with search |
| **GET** | `/CustomerMasterApi/GetCustomerMasterById/{publicId}` | Get single guest record |
| **POST** | `/CustomerMasterApi/AddCustomerMaster` | Register a new customer |
| **PUT** | `/CustomerMasterApi/EditCustomerMaster` | Update guest details |
| **DELETE** | `/CustomerMasterApi/DeleteCustomerMaster/{publicId}` | Delete customer record |

### Reservations API (`ReservationMasterApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/ReservationMasterApi/GetReservationMaster` | List reservations with search and pagination |
| **GET** | `/ReservationMasterApi/GetReservationMasterById/{publicId}` | Get single reservation details |
| **POST** | `/ReservationMasterApi/AddReservationMaster` | Schedule a new reservation |
| **PUT** | `/ReservationMasterApi/EditReservationMaster` | Update reservation details |
| **DELETE** | `/ReservationMasterApi/DeleteReservationMaster/{publicId}` | Cancel and delete reservation |

### Payment Methods API (`PaymentMethodMasterApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/PaymentMethodMasterApi/GetPaymentMethodMaster` | List active payment methods |
| **GET** | `/PaymentMethodMasterApi/GetPaymentMethodMasterById/{publicId}` | Get details of payment method |
| **POST** | `/PaymentMethodMasterApi/AddPaymentMethodMaster` | Create new payment method |
| **PUT** | `/PaymentMethodMasterApi/EditPaymentMethodMaster` | Update payment method |
| **DELETE** | `/PaymentMethodMasterApi/DeletePaymentMethodMaster/{publicId}` | Delete payment method |

### Payments API (`PaymentMasterApiController`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/PaymentMasterApi/GetPaymentMaster` | List recorded payment transactions |
| **GET** | `/PaymentMasterApi/GetPaymentMasterById/{publicId}` | Get single payment details |
| **POST** | `/PaymentMasterApi/AddPaymentMaster` | Register a reservation deposit payment |
| **PUT** | `/PaymentMasterApi/EditPaymentMaster` | Update payment details |
| **DELETE** | `/PaymentMasterApi/DeletePaymentMaster/{publicId}` | Delete transaction record |

---

## 🔄 Common Response Format
```json
{
  "Success": true,
  "Message": "Operation successful",
  "Data": { ... },
  "StatusCode": 200,
  "TotalCount": 5
}
```

---

### 🛠️ Important Notes:
- All IDs used for updates/deletes must be **GUIDs**.
- Dates should be in **ISO 8601** format (`YYYY-MM-DD`).
- Pagination parameters: `pageNumber` and `pageSize`.

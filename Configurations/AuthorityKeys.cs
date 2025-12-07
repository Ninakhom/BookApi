namespace BookApi.Configurations
{
    /// <summary>
    /// รายการ Authority Keys ทั้งหมดในระบบ
    /// ใช้สำหรับ Seed Data และ Reference
    /// </summary>
    public static class AuthorityKeys
    {
        // Role Management
        public const string RoleRead = "Role:Read";
        public const string RoleCreate = "Role:Create";
        public const string RoleUpdate = "Role:Update";
        public const string RoleDelete = "Role:Delete";

        // Authority Management
        public const string AuthorityRead = "Authority:Read";
        public const string AuthorityCreate = "Authority:Create";
        public const string AuthorityUpdate = "Authority:Update";
        public const string AuthorityDelete = "Authority:Delete";

        // RoleAuthority Management
        public const string RoleAuthorityRead = "RoleAuthority:Read";
        public const string RoleAuthorityAssign = "RoleAuthority:Assign";
        public const string RoleAuthorityRemove = "RoleAuthority:Remove";

        // User Management
        public const string UserRead = "User:Read";
        public const string UserCreate = "User:Create";
        public const string UserUpdate = "User:Update";
        public const string UserDelete = "User:Delete";

        // Author Management
        public const string AuthorRead = "Author:Read";
        public const string AuthorCreate = "Author:Create";
        public const string AuthorUpdate = "Author:Update";
        public const string AuthorDelete = "Author:Delete";

        // Book Management
        public const string BookRead = "Book:Read";
        public const string BookCreate = "Book:Create";
        public const string BookUpdate = "Book:Update";
        public const string BookDelete = "Book:Delete";

        // Category Management
        public const string CategoryRead = "Category:Read";
        public const string CategoryCreate = "Category:Create";
        public const string CategoryUpdate = "Category:Update";
        public const string CategoryDelete = "Category:Delete";

        // Order Management
        public const string OrderRead = "Order:Read";
        public const string OrderCreate = "Order:Create";
        public const string OrderUpdate = "Order:Update";
        public const string OrderDelete = "Order:Delete";

        /// <summary>
        /// รายการ Authority ทั้งหมดสำหรับ Seed Data
        /// </summary>
        public static readonly (string Key, string Description)[] AllAuthorities =
        [
            // Role
            (RoleRead, "ดูข้อมูล Role"),
            (RoleCreate, "สร้าง Role ใหม่"),
            (RoleUpdate, "แก้ไข Role"),
            (RoleDelete, "ลบ Role"),

            // Authority
            (AuthorityRead, "ดูข้อมูล Authority"),
            (AuthorityCreate, "สร้าง Authority ใหม่"),
            (AuthorityUpdate, "แก้ไข Authority"),
            (AuthorityDelete, "ลบ Authority"),

            // RoleAuthority
            (RoleAuthorityRead, "ดู Authority ของ Role"),
            (RoleAuthorityAssign, "กำหนด Authority ให้ Role"),
            (RoleAuthorityRemove, "ลบ Authority ออกจาก Role"),

            // User
            (UserRead, "ดูข้อมูลผู้ใช้"),
            (UserCreate, "สร้างผู้ใช้ใหม่"),
            (UserUpdate, "แก้ไขข้อมูลผู้ใช้"),
            (UserDelete, "ลบผู้ใช้"),

            // Author
            (AuthorRead, "ดูข้อมูลนักเขียน"),
            (AuthorCreate, "เพิ่มนักเขียน"),
            (AuthorUpdate, "แก้ไขข้อมูลนักเขียน"),
            (AuthorDelete, "ลบนักเขียน"),

            // Book
            (BookRead, "ดูข้อมูลหนังสือ"),
            (BookCreate, "เพิ่มหนังสือ"),
            (BookUpdate, "แก้ไขข้อมูลหนังสือ"),
            (BookDelete, "ลบหนังสือ"),

            // Category
            (CategoryRead, "ดูหมวดหมู่"),
            (CategoryCreate, "สร้างหมวดหมู่"),
            (CategoryUpdate, "แก้ไขหมวดหมู่"),
            (CategoryDelete, "ลบหมวดหมู่"),

            // Order
            (OrderRead, "ดูคำสั่งซื้อ"),
            (OrderCreate, "สร้างคำสั่งซื้อ"),
            (OrderUpdate, "แก้ไขคำสั่งซื้อ"),
            (OrderDelete, "ยกเลิกคำสั่งซื้อ"),
        ];
    }
}

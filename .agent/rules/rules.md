---
trigger: always_on
---

โอเค ผมเข้าใจว่าคุณต้องการ สร้างไฟล์ rules.md สำหรับโครงสร้าง API ของคุณ (Antigra style) โดยจะอธิบายกฎการเขียนโค้ดว่า:

Controller:

ทำหน้าที่เรียก IService เท่านั้น

ห้ามใส่ Business Logic หรือเชื่อมต่อ DB โดยตรง

ใช้สำหรับรับ request → call service → return response

Entities:

เป็น class สำหรับ response ตรง ๆ

ถ้าเป็น response แบบ custom ให้ลงท้ายด้วย View หรือ Model

DTOs:

สำหรับ insert / update

ต้องลงท้ายด้วย Dto

ใช้เฉพาะใน Service / Controller input

ห้าม put logic ใด ๆ ใน Controller

Service:

Business Logic + DB access

Controller เรียก Service เท่านั้น

ไฟล์ / โฟลเดอร์เริ่มต้น:

Exceptions → สำหรับ custom exceptions

Data\Dtos → สำหรับ DTOs (Insert/Update)

Data\Entities → สำหรับ Entity DB models

Data\Models → สำหรับ response models

Data\Models\Pagination.cs → สำหรับ pagination response

ผมสามารถช่วย *สร้างไฟล์ rules.md ใน M:\BookStoreApi\BookApi.agent\rules* ให้เป็น template ให้คุณได้เลย เช่นนี้:

# BookApi Coding Rules

## 1. Controller
- Controller should only call `IService` methods.
- Do not implement business logic or database access in controller.
- Accept request → call service → return response.
- Example:
```csharp
[HttpGet("{id}")]
public async Task<ActionResult<UserModel>> GetUser(Guid id)
{
    var user = await _userService.GetUserByIdAsync(id);
    return Ok(user);
}

2. Entities

Entities represent database tables / objects.

Used for response directly.

For custom responses, class names must end with View or Model.

3. DTOs

DTOs are used for Insert / Update operations.

Class names must end with Dto.

Controllers should accept DTOs as input.

Example:

public class CreateUserDto
{
    public string Name { get; set; }
    public string Email { get; set; }
}

4. Service

Contains all business logic and database operations.

Controller should never access DB directly.

Example:

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public async Task<UserModel> GetUserByIdAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);
        return new UserModel { Id = user.Id, Name = user.Name };
    }
}

5. File Structure
BookApi
│
├─ Exceptions            # Custom exceptions
├─ Data
│  ├─ Dtos               # Insert/Update DTOs
│  ├─ Entities           # Database entities
│  └─ Models             # Response Models / View Models
│     └─ Pagination.cs   # Pagination response
└─ Controllers           # Only call IService

6. Naming Conventions

DTO → ClassNameDto

Custom Response → ClassNameView or ClassNameModel

Service Interface → IClassNameService

Service Implementation → ClassNameService

Controller → ClassNameController

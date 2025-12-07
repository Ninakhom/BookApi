using BookApi.Data.DatabaseContext;
using BookApi.Data.Entities;
using BookApi.Data.Models;
using BookApi.Services.Interfaces;

namespace BookApi.Services
{
    public class AuthorService(DatabaseContext context):GenericService<Author, int>(context), IAuthorService
    {
        
        public override async Task<Pagination<Author>> GetAllAsync(Filter filter)
        {
            IQueryable<Author> query = db.Authors;
            // 1. ✅ ใช้ Search Filter กับ FirstName และ LastName
            if (!string.IsNullOrEmpty(filter.Search))
            {
                var searchTerm = filter.Search.Trim().ToLower();
                // ค้นหาจากชื่อจริง, นามสกุล, หรือชื่อเต็ม (Firstname + Lastname)
                query = query.Where(a =>
                    a.FirstName.ToLower().Contains(searchTerm) ||
                    a.LastName.ToLower().Contains(searchTerm) ||
                    (a.FirstName + " " + a.LastName).ToLower().Contains(searchTerm)
                );
            }
            if (filter.DateStart.HasValue)
            {
                var startDate = filter.DateStart.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(a => a.CreatedAtUtc >= startDate);
            }
            if (filter.DateEnd.HasValue)
            {
                var endDate = filter.DateEnd.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(a => a.CreatedAtUtc <= endDate);
            }

            switch (filter.OrderBy?.ToLower())
            {
                case "firstname":
                    query = filter.OrderDirection?.ToLower() == "asc"
                        ? query.OrderBy(a => a.FirstName)
                        : query.OrderByDescending(a => a.FirstName);
                    break;
                case "lastname":
                    query = filter.OrderDirection?.ToLower() == "asc"
                        ? query.OrderBy(a => a.LastName)
                        : query.OrderByDescending(a => a.LastName);
                    break;
                case "date":
                    query = filter.OrderDirection?.ToLower() == "asc"
                       ? query.OrderBy(a => a.CreatedAtUtc)
                       : query.OrderByDescending(a => a.CreatedAtUtc);
                    break;
                default: // Default sort
                    query = query.OrderByDescending(a => a.AuthorId);
                    break;
            }

            // 4. ✅ ส่ง IQueryable ที่ผ่านการ filter/sort แล้วไปให้ Pagination จัดการ
            // ต้องเป็น Pagination<Author> ไม่ใช่ Pagination<Book>
            return await Pagination<Author>.CreateAsync(query, filter.Page, filter.PageSize);
        }
       
    }
}

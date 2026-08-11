\# TimeFlow Architecture



\# 1. Technology Stack



\## Frontend



\- React

\- TypeScript

\- Tailwind CSS

\- Vite

\- React Router

\- TanStack Query



\## Backend



\- ASP.NET Core Web API

\- C#

\- Dapper



\## Database



\- PostgreSQL



\---



\# 2. System Architecture



Frontend



React + TypeScript



&#x20;       ↓



HTTP / JSON



&#x20;       ↓



ASP.NET Core Web API



&#x20;       ↓



Controller



&#x20;       ↓



Service



&#x20;       ↓



Repository



&#x20;       ↓



Dapper



&#x20;       ↓



PostgreSQL



\---



\# 3. Frontend Responsibility



Frontend chịu trách nhiệm:



\- Hiển thị UI

\- Nhận input người dùng

\- Validation cơ bản

\- Gọi API

\- Hiển thị dữ liệu

\- Quản lý UI State



Frontend không xử lý Business Logic quan trọng.



\---



\# 4. Backend Responsibility



Backend chịu trách nhiệm:



\- API

\- Business Logic

\- Validation

\- Data Access

\- Authentication

\- Authorization



\---



\# 5. Database Responsibility



PostgreSQL chịu trách nhiệm:



\- Lưu dữ liệu

\- Quan hệ giữa các Entity

\- Constraint

\- Index

\- Data integrity



\---



\# 6. Backend Folder Structure



backend/



Controllers/



Services/



Repositories/



Models/



DTOs/



Database/



Program.cs



\---



\# 7. Controller



Controller chịu trách nhiệm:



\- Nhận HTTP Request

\- Validate request cơ bản

\- Gọi Service

\- Trả HTTP Response



Controller không nên chứa SQL.



Controller không nên chứa nhiều Business Logic.



\---



\# 8. Service



Service chịu trách nhiệm:



\- Business Logic

\- Validation nghiệp vụ

\- Điều phối Repository



Ví dụ:



TaskService



CreateTask()



CompleteTask()



SkipTask()



\---



\# 9. Repository



Repository chịu trách nhiệm giao tiếp với Database.



Ví dụ:



TaskRepository



GetAllAsync()



GetByIdAsync()



CreateAsync()



UpdateAsync()



DeleteAsync()



Repository sử dụng Dapper.



\---



\# 10. DTO



DTO dùng để truyền dữ liệu qua API.



Ví dụ:



CreateTaskDto



UpdateTaskDto



TaskResponseDto



Không nên expose trực tiếp Database Entity cho Frontend.



\---



\# 11. Request Flow



Ví dụ Create Task:



React Form



↓



POST /api/tasks



↓



TaskController



↓



TaskService



↓



TaskRepository



↓



Dapper



↓



PostgreSQL



↓



TaskRepository



↓



TaskService



↓



TaskController



↓



HTTP Response



↓



React



↓



Update UI



\---



\# 12. Architecture Principles



Project ưu tiên:



\- Simplicity

\- Readability

\- Maintainability

\- Separation of Concerns



Không sử dụng Architecture phức tạp nếu chưa thực sự cần.



Tránh:



\- Over-engineering

\- Premature abstraction

\- Unnecessary design patterns


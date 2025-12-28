# 🔐 MVC Auth Application  
## Role-Based Authentication & User Management System  
*(ASP.NET MVC – Beginner to Interview Ready Project)*

---

# 📌 1️⃣ Project Overview

## 🔹 Project Name
**MVC Auth Application – Role Based Authentication & User Management**

---

## 🔹 Purpose of the Project
This project is a **complete authentication and authorization system** built using **ASP.NET MVC (.NET Framework)**.

The project provides:
- Secure login & registration
- Role-based access (Admin / User)
- OTP-based password reset
- Admin user management
- Soft delete & restore users
- Secure session handling

---

## 🔹 Real-World Problem It Solves
In real companies:
- Normal users should not access admin pages
- Passwords must be secured
- Deleted users should be recoverable
- Admin actions must be controlled

This project follows **real enterprise practices**.

---

## 🔹 Who Uses This Project?

| Role | What They Can Do |
|---|---|
| **User** | Register, Login, Dashboard, Forgot Password |
| **Admin** | Manage users, Block/Unblock, Reset Password, Soft Delete, Restore |

---

# 🛠 2️⃣ Technology Stack (What, Why, Where)

## 🔹 ASP.NET MVC (.NET Framework)
**What:**  
Web framework based on MVC architecture.

**Why:**  
- Separation of concerns  
- Clean & maintainable code  

**Where Used:**  
- Controllers → request handling  
- Views → UI  
- Models → data  

---

## 🔹 Entity Framework (Database First)
**What:**  
ORM to work with SQL Server using C#.

**Why Database First:**  
- Enterprise database already exists  
- Easy mapping  

**Where Used:**  
- EDMX file  
- User entity  
- CRUD operations  

---

## 🔹 SQL Server
**Why:**  
- Secure  
- Scalable  
- Enterprise-ready  

Used to store:
- Users  
- Roles  
- Status flags  

---

## 🔹 Forms Authentication (Session Based)
**Why:**  
- Simple for beginners  
- Secure  

Used for:
- Login session  
- Role checks  
- Logout  

---

## 🔹 Bootstrap 5
Used for:
- Responsive UI  
- Tables  
- Forms  
- Modals  

---

## 🔹 JavaScript
Used for:
- Confirmation dialogs  
- UI interactions  

---

## 🔹 OTP & Email Service
Used for:
- Forgot password security  
- OTP verification  

---

# ⚙️ 3️⃣ Project Setup (From Scratch – Beginner Friendly)

## 🔹 Required Tools
- Visual Studio 2019/2022  
- SQL Server  
- SSMS  
- .NET Framework  

---

## 🔹 Steps to Run Project
1. Open Visual Studio  
2. Open `.sln` file  
3. Restore NuGet packages  
4. Open `Web.config`  
5. Configure connection string  
6. Build solution  
7. Run project  

---

# 📂 4️⃣ Folder Structure Explanation (VERY IMPORTANT)

## 📁 App_Start
Startup configuration files.

- `RouteConfig.cs`  
  → URL routing  
- `FilterConfig.cs`  
  → Global filters  

---

## 📁 Controllers
Handle HTTP requests.

### `AccountController`
- Login  
- Register  
- Logout  
- Forgot Password  
- OTP Verification  

### `AdminController`
- User list  
- Toggle status  
- Soft delete  
- Restore user  
- Reset password  

### `HomeController`
- Dashboard  
- Home page  

---

## 📁 Models
Database structure.

- `AuthDb.edmx`  
  → Database mapping  
- `User.cs`  
  → User entity  

---

## 📁 Helpers
Utility logic.

- Password hashing  
- OTP generation  
- Email sending  

---

## 📁 Views
UI pages.

### Account
- Login  
- Register  
- Forgot Password  

### Admin
- Users  
- Deleted Users  

### Home
- Dashboard  

### Shared
- `_Layout.cshtml`  

---

## 📁 Scripts
JavaScript libraries.

---

## 📁 Content
CSS files.

---

## 📄 Web.config
Contains:
- Connection string  
- SMTP settings  

---

## 📄 Global.asax
Application lifecycle events.

---

# 🔑 5️⃣ Authentication & Authorization Flow

## 🔹 Registration Flow
1. User fills registration form  
2. Password is hashed  
3. User saved in DB  
4. Default role = User  

---

## 🔹 Login Flow
1. User enters email & password  
2. Password hash verified  
3. Session created:
   - UserId  
   - FullName  
   - Role  
4. Redirect to dashboard  

---

## 🔹 Forgot Password Flow
1. User enters email  
2. OTP generated  
3. OTP sent via email  
4. OTP verified  
5. Password reset  

---

## 🔹 Admin Reset Password Flow
- Admin resets password directly  
- No OTP required  

---

## 🔹 Session Management
- Session created on login  
- Checked on every secured page  
- Cleared on logout  

---

## 🔹 Role-Based Authorization
| Role | Access |
|---|---|
| User | Dashboard |
| Admin | User Management |

---

# 🔄 6️⃣ Application Workflow (End-to-End)

## 👤 User Workflow
Login → Dashboard → Logout  

---

## 👨‍💼 Admin Workflow
Login → User Management  
→ Toggle / Delete / Reset  
→ Logout  

---

## 🔐 Forgot Password Workflow
Forgot Password  
→ OTP Verification  
→ Reset Password  
→ Login  

---

# 🗄 7️⃣ Database Design

## 🔹 User Table Fields

| Field | Meaning |
|---|---|
| UserId | Primary key |
| Email | Login identity |
| PasswordHash | Encrypted password |
| Role | Admin / User |
| IsActive | Block / Unblock |
| IsDeleted | Soft delete flag |

---

## 🔹 Why Soft Delete?
- Prevent permanent data loss  
- Allow restore  
- Useful for audit  

---

# 🔒 8️⃣ Security Practices

- Password hashing (BCrypt)  
- No plain-text passwords  
- Session validation  
- Role checks  
- Soft delete instead of hard delete  
- Confirmation dialogs  

---

# ⚠️ 9️⃣ Common Beginner Mistakes (Avoided)

| Beginner Mistake | How Project Avoids |
|---|---|
| Direct `.cshtml` access | Controller routing |
| No role validation | Session checks |
| Hard delete | Soft delete |
| Weak password | Hashing |
| Bad structure | MVC pattern |

---

# 🎤 🔟 Interview Explanation Section (MOST IMPORTANT)

## ⏱ 30-Second Explanation
> “This is an ASP.NET MVC role-based authentication system with OTP password reset, admin user management, soft delete, restore functionality, and secure session handling.”

---

## ⏱ 2–3 Minute Explanation
Explain:
- MVC architecture  
- Authentication flow  
- Admin operations  
- Security practices  

---

## ❓ Common Interview Questions

**Q: Why soft delete?**  
A: To preserve data and allow recovery.

**Q: How passwords are secured?**  
A: Using hashing, never stored in plain text.

**Q: How admin pages are secured?**  
A: Session-based role checks.

---

# ✅ Final Summary

After completing this project:
- Fresher understands full ASP.NET MVC flow  
- Interviewer sees real-world implementation  
- Candidate can explain confidently  

---

# 🚀 Future Enhancements
- Audit logs  
- Claims-based authentication  
- REST API  
- Angular frontend  

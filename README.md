# AI Marketing Automation Platform

Một platform marketing automation được xây dựng trên ASP.NET Core 8 với tích hợp AI (Gemini), email automation (SendGrid), và background jobs (Hangfire).

## 🚀 Tính năng chính

### 📧 Email Marketing
- Tạo và quản lý campaigns email
- Gửi email hàng loạt với tracking chi tiết
- Template email và personalization
- A/B testing cho campaigns

### 🤖 AI-Powered Content
- Tự động tạo nội dung email bằng Google Gemini AI
- Personalization nội dung cho từng contact
- Tối ưu hóa subject lines và email content
- Tạo variations của email templates

### 👥 Contact Management
- Import/Export contacts từ CSV
- Quản lý contact lists và segmentation
- Custom fields cho contacts
- Tracking engagement history

### 📊 Analytics & Reporting
- Dashboard với real-time metrics
- Email open/click tracking
- Campaign performance analytics
- Contact engagement insights

### ⚡ Background Processing
- Hangfire cho queue management
- Scheduled email campaigns
- Bulk operations processing
- Email delivery optimization

## 🛠️ Công nghệ sử dụng

- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: SQL Server với Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Email Service**: SendGrid
- **AI Platform**: Google Cloud AI Platform (Gemini)
- **Background Jobs**: Hangfire
- **CSV Processing**: CsvHelper
- **UI Framework**: Bootstrap 5

## 📋 Requirements

- .NET 8.0 SDK
- SQL Server (LocalDB hoặc SQL Server Express)
- Visual Studio 2022 hoặc VS Code
- SendGrid API Key (cho email functionality)
- Google Cloud Account (cho AI features)

## ⚙️ Cài đặt và Cấu hình

### 1. Clone Repository
```bash
git clone <repository-url>
cd AI_mar_auto
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Cấu hình Database
Cập nhật connection string trong `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AI_MarketingAuto;Trusted_Connection=true;MultipleActiveResultSets=true",
    "HangfireConnection": "Server=(localdb)\\mssqllocaldb;Database=AI_MarketingAuto_Hangfire;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 4. Cấu hình SendGrid
Đăng ký tài khoản SendGrid và lấy API key, sau đó cập nhật:
```json
{
  "SendGrid": {
    "ApiKey": "YOUR_SENDGRID_API_KEY_HERE",
    "FromEmail": "noreply@yourcompany.com",
    "FromName": "AI Marketing Auto"
  }
}
```

### 5. Cấu hình Google Cloud AI
Tạo project Google Cloud và enable AI Platform API:
```json
{
  "GoogleCloud": {
    "ProjectId": "your-google-cloud-project-id",
    "Location": "us-central1",
    "GeminiApiKey": "YOUR_GEMINI_API_KEY_HERE",
    "ServiceAccountKeyPath": "path/to/your/service-account-key.json"
  }
}
```

### 6. Tạo Database
```bash
dotnet ef database update
```

### 7. Chạy ứng dụng
```bash
dotnet run
```

Ứng dụng sẽ chạy tại: `https://localhost:7xxx`

## 📱 Sử dụng

### Đăng ký và Đăng nhập
1. Truy cập ứng dụng và đăng ký tài khoản mới
2. Đăng nhập để truy cập dashboard

### Quản lý Contacts
1. Vào `Contacts` để thêm contacts mới
2. Import hàng loạt từ CSV file
3. Export danh sách contacts

### Tạo Campaigns
1. Vào `Campaigns` để tạo campaign mới
2. Sử dụng AI để tạo nội dung email
3. Chọn contacts cho campaign
4. Gửi hoặc lên lịch campaign

### Xem Analytics
1. Dashboard hiển thị metrics tổng quan
2. Chi tiết performance từng campaign
3. Tracking email opens, clicks, unsubscribes

### Hangfire Dashboard
Truy cập `/hangfire` để xem background jobs dashboard.

## 🗂️ Cấu trúc Project

```
AI_mar_auto/
├── Controllers/           # MVC Controllers
│   ├── HomeController.cs
│   ├── CampaignsController.cs
│   └── ContactsController.cs
├── Models/               # Entity Models
│   ├── ApplicationUser.cs
│   ├── Campaign.cs
│   ├── Contact.cs
│   ├── EmailLog.cs
│   └── CampaignContact.cs
├── Data/                 # Entity Framework
│   └── ApplicationDbContext.cs
├── Services/             # Business Logic
│   ├── EmailService.cs
│   ├── GeminiAIService.cs
│   └── CsvImportService.cs
├── Views/                # Razor Views
├── wwwroot/              # Static Files
│   ├── uploads/          # File uploads
│   └── temp/             # Temporary files
└── Program.cs            # Application startup
```

## 📝 CSV Import Format

Để import contacts, CSV file cần có các columns sau:

| Column | Required | Description |
|--------|----------|-------------|
| Email | Yes | Email address |
| FirstName | No | First name |
| LastName | No | Last name |
| Company | No | Company name |
| PhoneNumber | No | Phone number |
| Country | No | Country |
| City | No | City |
| CustomFields | No | JSON custom data |

## 🔧 Customization

### Thêm Custom Fields
Modify `Contact` model và update database migration.

### Email Templates
Customize email templates trong Views hoặc tạo template engine.

### AI Prompts
Modify prompts trong `GeminiAIService` để tối ưu AI responses.

## 🚀 Deployment

### Azure App Service
1. Tạo App Service và SQL Database
2. Cập nhật connection strings
3. Deploy từ Visual Studio hoặc CI/CD

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
COPY bin/Release/net8.0/publish/ App/
WORKDIR /App
ENTRYPOINT ["dotnet", "AI_mar_auto.dll"]
```

## 🤝 Contributing

1. Fork project
2. Tạo feature branch
3. Commit changes
4. Push to branch
5. Create Pull Request

## 📄 License

MIT License - xem [LICENSE](LICENSE) file để biết thêm chi tiết.

## 🆘 Support

Nếu gặp vấn đề, vui lòng tạo issue trên GitHub repository.

---

**Happy Marketing! 🎯📧** 
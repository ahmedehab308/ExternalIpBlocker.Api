# External IP Blocker API

A professional .NET Web API designed for country-based access control and IP geolocation validation using in-memory storage.

## Key Features
- **Country Management:** Block/Unblock countries (Permanent & Temporal).
- **IP Lookup:** Fetch location and ISP details via third-party API (ipapi.co).
- **Security Check:** Automatic caller IP detection and block verification.
- **Audit Logs:** Paginated history of blocked attempts with User-Agent tracking.
- **Background Worker:** Automated cleanup of expired temporal blocks.

## Technical Specifications
- **Framework:** .NET 8/9
- **Architecture:** Clean Architecture (Controller-Service-Repository).
- **Concurrency:** Thread-safe operations using `ConcurrentDictionary` and `ConcurrentBag`.
- **Documentation:** Fully documented with Swagger UI.

## Getting Started
1. **Clone Repository:**
   ```bash
   git clone [https://github.com/ahmedehab308/ExternalIpBlocker.Api.git](https://github.com/ahmedehab308/ExternalIpBlocker.Api.git)

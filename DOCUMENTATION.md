# 📚 TÀI LIỆU HƯỚNG DẪN DỰ ÁN LAB7 - HỆ THỐNG QUẢN LÝ

## 📑 Mục lục

1. [Tổng quan](#tổng-quan)
2. [Kiến trúc hệ thống](#kiến-trúc-hệ-thống)
3. [Cài đặt và Chạy dự án](#cài-đặt-và-chạy-dự-án)
4. [Phần 1: Quản lý Sản phẩm](#phần-1-quản-lý-sản-phẩm)
5. [Phần 2: Hệ thống Đặt hàng](#phần-2-hệ-thống-đặt-hàng)
6. [Phần 3: Quản lý Blog](#phần-3-quản-lý-blog)
7. [Frontend - Vue.js](#frontend---vuejs)
8. [API Documentation](#api-documentation)
9. [Best Practices](#best-practices)
10. [Các lỗi thường gặp](#các-lỗi-thường-gặp)
11. [FAQ](#faq)

---

## 🎯 Tổng quan

### Mục đích dự án

Dự án **Lab7** là một hệ thống quản lý toàn diện được xây dựng bằng **ASP.NET Core 9.0** (Backend) và **Vue.js 3** (Frontend), bao gồm 3 module chính:

1. **Quản lý Sản phẩm**: CRUD operations cho sản phẩm
2. **Hệ thống Đặt hàng**: Quản lý đơn hàng với dynamic fields và validation
3. **Quản lý Blog**: Quản lý bài viết và bình luận với real-time updates

### Công nghệ sử dụng

**Backend:**
- ASP.NET Core 9.0 (Web API)
- C# với .NET 9.0
- In-memory storage (ConcurrentDictionary)
- Swagger/OpenAPI

**Frontend:**
- Vue.js 3 (CDN)
- Axios (HTTP Client)
- Font Awesome (Icons)
- CSS3 với Glassmorphism design

### Kiến trúc tổng thể

```
┌─────────────────┐
│   Frontend      │
│   Vue.js 3      │
│   (wwwroot/)    │
└────────┬────────┘
         │ HTTP/REST API
         ▼
┌─────────────────┐
│   Controllers   │
│   (API Layer)   │
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│   Services      │
│   (Business     │
│    Logic)       │
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│   Models        │
│   (Data Models)  │
└─────────────────┘
```

---

## 🏗️ Kiến trúc hệ thống

### Cấu trúc thư mục

```
Lab7/
├── Controllers/          # API Controllers
│   ├── ProductsController.cs
│   ├── OrdersController.cs
│   └── PostsController.cs
├── Models/              # Data Models
│   ├── Product.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── Post.cs
│   └── Comment.cs
├── Services/            # Business Logic Layer
│   ├── IProductService.cs & ProductService.cs
│   ├── IOrderService.cs & OrderService.cs
│   └── IBlogService.cs & BlogService.cs
├── wwwroot/             # Frontend Files
│   ├── index.html
│   ├── css/
│   │   └── style.css
│   ├── js/
│   │   └── app.js
│   └── img/
│       ├── 1.jpg
│       ├── 2.jpg
│       └── 3.jpg
├── Program.cs            # Application Entry Point
└── Lab7.csproj          # Project Configuration
```

### Design Pattern

**Repository Pattern**: Services layer đóng vai trò như repository, quản lý data access.

**Dependency Injection**: Tất cả services được đăng ký trong `Program.cs` và inject vào Controllers.

**Separation of Concerns**: 
- Controllers: Xử lý HTTP requests/responses
- Services: Business logic và data validation
- Models: Data structure

---

## 🚀 Cài đặt và Chạy dự án

### Yêu cầu hệ thống

- .NET SDK 9.0 hoặc cao hơn
- Visual Studio 2022 hoặc VS Code
- Trình duyệt hiện đại (Chrome, Edge, Firefox)

### Các bước cài đặt

1. **Clone hoặc mở project**
   ```bash
   cd D:\SD20103\C#6\Lab\Lab7
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build project**
   ```bash
   dotnet build
   ```

4. **Chạy ứng dụng**
   ```bash
   dotnet run
   ```

5. **Truy cập ứng dụng**
   - Frontend: `https://localhost:7170` hoặc `http://localhost:5203`
   - Swagger API: `https://localhost:7170/swagger`

### Cấu hình

File `Program.cs` đã được cấu hình sẵn:
- Swagger UI cho development
- CORS cho phép tất cả origins
- Static files serving
- API routing

---

## 📦 Phần 1: Quản lý Sản phẩm

### Mô tả

Module quản lý sản phẩm cho phép thực hiện các thao tác CRUD (Create, Read, Update, Delete) đầy đủ cho sản phẩm.

### Model

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}
```

**Giải thích:**
- `Id`: Mã định danh duy nhất (tự động tăng)
- `Name`: Tên sản phẩm (bắt buộc)
- `Price`: Giá sản phẩm (decimal, không được âm)
- `Category`: Danh mục sản phẩm

### API Endpoints

#### 1. Lấy danh sách sản phẩm
```
GET /api/products
```
**Response:**
```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 999.99,
    "category": "Electronics"
  }
]
```

#### 2. Lấy sản phẩm theo ID
```
GET /api/products/{id}
```

#### 3. Tạo sản phẩm mới
```
POST /api/products
Content-Type: application/json

{
  "name": "Tablet",
  "price": 499.99,
  "category": "Electronics"
}
```

**Validation:**
- `name` không được rỗng
- `price` phải >= 0

#### 4. Cập nhật sản phẩm
```
PUT /api/products/{id}
Content-Type: application/json

{
  "id": 1,
  "name": "Laptop Pro",
  "price": 1299.99,
  "category": "Electronics"
}
```

#### 5. Xóa sản phẩm
```
DELETE /api/products/{id}
```

### Service Layer

**ProductService** sử dụng `ConcurrentDictionary` để lưu trữ in-memory:
- Thread-safe operations
- Tự động tăng ID
- Khởi tạo với sample data

### Frontend Implementation

**Vue.js Components:**
- `loadProducts()`: Load danh sách từ API
- `saveProduct()`: Lưu sản phẩm mới hoặc cập nhật
- `editProduct(product)`: Mở form edit với data sản phẩm
- `deleteProduct(id)`: Xóa sản phẩm với confirmation

**Ví dụ sử dụng:**
```javascript
// Load danh sách
await this.loadProducts();

// Tạo mới
this.productForm = {
    name: "New Product",
    price: 99.99,
    category: "Electronics"
};
await this.saveProduct();
```

---

## 🛒 Phần 2: Hệ thống Đặt hàng

### Mô tả

Module quản lý đơn hàng với tính năng dynamic fields (thêm/xóa sản phẩm), validation số lượng, và tính tổng tiền tự động.

### Models

```csharp
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
```

**Quan hệ:** Order (1) - OrderItem (n) - One-to-Many

### API Endpoints

#### 1. Lấy danh sách đơn hàng (kèm items)
```
GET /api/orders
```
**Response:**
```json
[
  {
    "id": 1,
    "customerName": "Nguyễn Văn A",
    "orderDate": "2024-01-15T10:30:00Z",
    "items": [
      {
        "id": 1,
        "productId": 1,
        "quantity": 2
      }
    ]
  }
]
```

#### 2. Tạo đơn hàng mới
```
POST /api/orders
Content-Type: application/json

{
  "customerName": "Nguyễn Văn A",
  "items": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 2,
      "quantity": 3
    }
  ]
}
```

**Validation (Backend):**
- `customerName` không được rỗng
- Phải có ít nhất 1 item
- `quantity` phải > 0 cho mỗi item
- `productId` phải tồn tại trong hệ thống

### Business Logic

**OrderService.CreateOrder()** thực hiện:
1. Validate items không rỗng
2. Validate quantity > 0 cho từng item
3. Validate product tồn tại
4. Tạo Order với OrderDate = DateTime.UtcNow
5. Tự động gán ID cho Order và OrderItems

### Frontend Implementation

#### Dynamic Fields

**Thêm sản phẩm:**
```javascript
addOrderItem() {
    this.orderForm.items.push({ productId: '', quantity: 1 });
}
```

**Xóa sản phẩm:**
```javascript
removeOrderItem(index) {
    if (this.orderForm.items.length > 1) {
        this.orderForm.items.splice(index, 1);
    }
}
```

#### Tính tổng tiền tự động

**Computed Property:**
```javascript
computed: {
    calculateOrderTotal() {
        return this.orderForm.items.reduce((total, item) => {
            const product = this.products.find(p => p.id === parseInt(item.productId));
            if (product && item.quantity > 0) {
                return total + (product.price * item.quantity);
            }
            return total;
        }, 0);
    }
}
```

**Hiển thị:**
```html
<label>Tổng tiền: {{ formatPrice(calculateOrderTotal) }}</label>
```

**Lưu ý:**
- Tổng tiền tự động cập nhật khi thay đổi sản phẩm hoặc số lượng
- Chỉ tính các sản phẩm hợp lệ (có productId và quantity > 0)

---

## 📝 Phần 3: Quản lý Blog

### Mô tả

Module quản lý blog với tính năng posts và comments, có watch mechanism để reload comments khi postId thay đổi.

### Models

```csharp
public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public List<Comment> Comments { get; set; } = new();
}

public class Comment
{
    public int Id { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}
```

**Quan hệ:** Post (1) - Comment (n) - One-to-Many

### API Endpoints

#### 1. Lấy danh sách posts
```
GET /api/posts
```

#### 2. Lấy post theo ID
```
GET /api/posts/{id}
```

#### 3. Lấy comments của post
```
GET /api/posts/{id}/comments
```

**Response:**
```json
[
  {
    "id": 1,
    "author": "Thanh",
    "text": "Bài viết rất hay!"
  }
]
```

#### 4. Thêm comment
```
POST /api/posts/{id}/comments
Content-Type: application/json

{
  "author": "Hóa",
  "text": "Cảm ơn bạn đã chia sẻ!"
}
```

**Validation:**
- `author` không được rỗng (backend + frontend)
- `text` không được rỗng (backend + frontend)

### Watch Mechanism

**Vue.js Watch:**
```javascript
watch: {
    selectedPost(newPost) {
        if (newPost && newPost.id) {
            this.loadComments(newPost.id);
        }
    }
}
```

**Cách hoạt động:**
1. Khi user chọn post mới → `selectedPost` thay đổi
2. Watch tự động detect thay đổi
3. Gọi `loadComments(newPost.id)` để reload comments
4. Comments được cập nhật real-time

**Lợi ích:**
- Không cần manually reload khi switch giữa các posts
- Đảm bảo comments luôn sync với post hiện tại
- UX tốt hơn

### Frontend Implementation

**Load comments khi select post:**
```javascript
async selectPost(postId) {
    const post = await this.apiCall('get', `/posts/${postId}`);
    this.selectedPost = post;  // Trigger watch
    await this.loadComments(postId);
}
```

**Add comment với validation:**
```javascript
async addComment() {
    if (!this.commentForm.author.trim()) {
        this.showMessage('Vui lòng nhập tên tác giả', 'error');
        return;
    }
    
    if (!this.commentForm.text.trim()) {
        this.showMessage('Vui lòng nhập nội dung bình luận', 'error');
        return;
    }
    
    await this.apiCall('post', `/posts/${this.selectedPost.id}/comments`, {
        author: this.commentForm.author.trim(),
        text: this.commentForm.text.trim()
    });
    
    await this.loadComments(this.selectedPost.id);  // Reload sau khi thêm
}
```

---

## 🎨 Frontend - Vue.js

### Cấu trúc Vue App

**Main Component:**
```javascript
createApp({
    data() {
        return {
            activeTab: 'products',      // Tab hiện tại
            products: [],                // Danh sách sản phẩm
            orders: [],                 // Danh sách đơn hàng
            posts: [],                  // Danh sách posts
            comments: [],               // Comments của post
            selectedPost: null,         // Post đang chọn
            // ... forms data
        }
    },
    computed: {
        calculateOrderTotal() { ... }   // Tính tổng tiền
    },
    watch: {
        selectedPost(newPost) { ... }   // Watch post changes
    },
    methods: { ... }
})
```

### API Communication

**Centralized API Call:**
```javascript
async apiCall(method, endpoint, data = null) {
    try {
        const config = {
            method,
            url: `${this.apiBaseUrl}${endpoint}`,
            headers: { 'Content-Type': 'application/json' }
        };
        if (data) config.data = data;
        
        const response = await axios(config);
        return response.data;
    } catch (error) {
        // Error handling với user-friendly message
        const errorMessage = error.response?.data?.message || 
                            error.response?.data || 
                            error.message || 
                            'Có lỗi xảy ra';
        this.showMessage(errorMessage, 'error');
        throw error;
    }
}
```

**Lợi ích:**
- Code DRY (Don't Repeat Yourself)
- Error handling nhất quán
- Dễ maintain và debug

### Design System

**Glassmorphism Theme:**
- Background trắng tối giản
- Backdrop-filter blur cho hiệu ứng glass
- Màu chữ đồng bộ (đen)
- Buttons với màu sắc phân biệt theo chức năng

**Responsive Design:**
- Mobile-first approach
- Grid layout tự động điều chỉnh
- Touch-friendly buttons

---

## 📡 API Documentation

### Base URL
```
https://localhost:7170/api
http://localhost:5203/api
```

### Authentication
Hiện tại không có authentication. Có thể thêm JWT/Bearer token nếu cần.

### Response Format

**Success:**
```json
{
  "id": 1,
  "name": "Product Name",
  ...
}
```

**Error:**
```json
{
  "message": "Error message here"
}
```

### HTTP Status Codes

- `200 OK`: Request thành công
- `201 Created`: Resource được tạo thành công
- `204 No Content`: Delete/Update thành công
- `400 Bad Request`: Validation error
- `404 Not Found`: Resource không tồn tại
- `500 Internal Server Error`: Server error

---

## 💡 Best Practices

### 1. Error Handling

**Backend:**
```csharp
try {
    // Business logic
} catch (Exception ex) {
    _logger.LogError(ex, "Error message");
    return StatusCode(500, "User-friendly error message");
}
```

**Frontend:**
```javascript
try {
    await this.apiCall('post', '/products', data);
} catch (error) {
    // Error đã được handle trong apiCall
    // Không cần duplicate handling
}
```

### 2. Validation

**Nguyên tắc:**
- Validate ở cả **backend** (bảo mật) và **frontend** (UX)
- Backend validation là bắt buộc
- Frontend validation để improve UX

**Ví dụ:**
```csharp
// Backend
if (string.IsNullOrWhiteSpace(comment.Author))
{
    return BadRequest("Author is required and cannot be empty.");
}
```

```javascript
// Frontend
if (!this.commentForm.author.trim()) {
    this.showMessage('Vui lòng nhập tên tác giả', 'error');
    return;
}
```

### 3. Thread Safety

**Sử dụng ConcurrentDictionary:**
- Thread-safe operations
- Phù hợp cho in-memory storage
- Không cần lock manual

```csharp
private readonly ConcurrentDictionary<int, Product> _products = new();
```

### 4. ID Generation

**Sử dụng Interlocked.Increment:**
- Thread-safe ID generation
- Tránh race condition
- Đảm bảo ID unique

```csharp
product.Id = Interlocked.Increment(ref _nextId);
```

### 5. Code Organization

**Separation of Concerns:**
- Controllers: Chỉ xử lý HTTP
- Services: Business logic
- Models: Data structure

**Single Responsibility:**
- Mỗi class/service chỉ có một trách nhiệm
- Dễ test và maintain

---

## ⚠️ Các lỗi thường gặp

### 1. CORS Error

**Triệu chứng:**
```
Access to XMLHttpRequest has been blocked by CORS policy
```

**Giải pháp:**
- Đảm bảo CORS đã được cấu hình trong `Program.cs`
- Kiểm tra `app.UseCors()` được gọi trước `app.UseAuthorization()`

### 2. 404 Not Found khi truy cập Frontend

**Nguyên nhân:**
- Static files chưa được enable
- Route không đúng

**Giải pháp:**
```csharp
app.UseStaticFiles();
app.MapFallbackToFile("index.html");
```

### 3. Validation không hoạt động

**Kiểm tra:**
- Backend validation đã implement chưa?
- Frontend có gửi đúng data format không?
- API response có error message không?

### 4. Watch không trigger

**Nguyên nhân:**
- `selectedPost` được assign object mới chưa?
- Watch có đúng syntax không?

**Giải pháp:**
```javascript
// Đúng
this.selectedPost = { ...newPost };  // Object mới

// Sai
this.selectedPost.property = value;  // Không trigger watch
```

### 5. Tính tổng tiền sai

**Kiểm tra:**
- `products` array đã load chưa?
- `productId` có match với `products` không?
- `quantity` có đúng type (number) không?

**Debug:**
```javascript
console.log('Products:', this.products);
console.log('Order Items:', this.orderForm.items);
console.log('Total:', this.calculateOrderTotal);
```

### 6. Comments không reload

**Kiểm tra:**
- Watch có đúng syntax không?
- `selectedPost.id` có tồn tại không?
- API call có thành công không?

---

## ❓ FAQ

### Q1: Làm thế nào để thêm database thay vì in-memory storage?

**A:** Thay thế Services layer bằng Entity Framework Core:

1. **Thêm package:**
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.InMemory
   ```

2. **Tạo DbContext:**
   ```csharp
   public class AppDbContext : DbContext
   {
       public DbSet<Product> Products { get; set; }
       public DbSet<Order> Orders { get; set; }
       // ...
   }
   ```

3. **Register trong Program.cs:**
   ```csharp
   builder.Services.AddDbContext<AppDbContext>(options =>
       options.UseInMemoryDatabase("Lab7Db"));
   ```

4. **Update Services để inject DbContext**

### Q2: Có thể thêm authentication không?

**A:** Có, sử dụng JWT Bearer Token:

1. **Thêm package:**
   ```bash
   dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
   ```

2. **Cấu hình trong Program.cs:**
   ```csharp
   builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(options => { ... });
   ```

3. **Thêm `[Authorize]` attribute vào Controllers**

### Q3: Làm thế nào để deploy lên production?

**A:** 

1. **Build release:**
   ```bash
   dotnet publish -c Release
   ```

2. **Deploy options:**
   - Azure App Service
   - IIS
   - Docker container
   - Linux server với Nginx

3. **Cấu hình:**
   - Update CORS policy cho production domain
   - Enable HTTPS
   - Setup connection string (nếu dùng database)

### Q4: Tại sao dùng ConcurrentDictionary thay vì List?

**A:**
- **Thread-safe**: An toàn với multiple requests
- **Performance**: O(1) lookup time
- **Không cần lock**: Tự động handle concurrency

### Q5: Làm thế nào để thêm pagination?

**A:** 

**Backend:**
```csharp
[HttpGet]
public IActionResult GetProducts(int page = 1, int pageSize = 10)
{
    var products = _productService.GetAllProducts()
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToList();
    
    return Ok(new { 
        data: products, 
        total: _productService.GetTotalCount(),
        page,
        pageSize 
    });
}
```

**Frontend:**
```javascript
data() {
    return {
        currentPage: 1,
        pageSize: 10,
        totalPages: 0
    }
}
```

### Q6: Có thể thêm file upload không?

**A:** Có, sử dụng `IFormFile`:

**Backend:**
```csharp
[HttpPost("upload")]
public async Task<IActionResult> UploadImage(IFormFile file)
{
    if (file == null || file.Length == 0)
        return BadRequest("File is required");
    
    var path = Path.Combine("wwwroot", "uploads", file.FileName);
    using (var stream = new FileStream(path, FileMode.Create))
    {
        await file.CopyToAsync(stream);
    }
    
    return Ok(new { path });
}
```

### Q7: Làm thế nào để test API?

**A:** 

1. **Swagger UI**: `https://localhost:7170/swagger`
2. **Postman/Insomnia**: Import từ Swagger
3. **Unit Tests**: Sử dụng xUnit
4. **Integration Tests**: ASP.NET Core Test Host

### Q8: Tại sao dùng watch thay vì computed?

**A:**
- **Watch**: Side effects (gọi API, update state)
- **Computed**: Tính toán giá trị từ data hiện có

Trong trường hợp này, cần **gọi API** khi postId thay đổi → Dùng **watch**.

### Q9: Có thể cache data không?

**A:** Có, sử dụng **MemoryCache**:

```csharp
builder.Services.AddMemoryCache();

// Trong Service
public IEnumerable<Product> GetAllProducts()
{
    if (_cache.TryGetValue("products", out IEnumerable<Product> products))
        return products;
    
    products = _products.Values.OrderBy(p => p.Id);
    _cache.Set("products", products, TimeSpan.FromMinutes(5));
    return products;
}
```

### Q10: Làm thế nào để handle loading state?

**A:** Thêm loading state vào Vue:

```javascript
data() {
    return {
        isLoading: false
    }
},
methods: {
    async loadProducts() {
        this.isLoading = true;
        try {
            this.products = await this.apiCall('get', '/products');
        } finally {
            this.isLoading = false;
        }
    }
}
```

**HTML:**
```html
<div v-if="isLoading">Đang tải...</div>
<div v-else>Content here</div>
```

---

## 🔧 Maintenance và Troubleshooting

### Logging

**Backend logging:**
- Sử dụng `ILogger<T>` được inject vào Controllers
- Log levels: Information, Warning, Error
- Có thể cấu hình trong `appsettings.json`

**Frontend logging:**
- `console.log()` cho development
- `console.error()` cho errors
- Có thể integrate với logging service

### Performance Tips

1. **Lazy Loading**: Chỉ load data khi cần
2. **Debounce**: Debounce search input
3. **Pagination**: Không load tất cả data một lúc
4. **Caching**: Cache static data

### Security Considerations

1. **Input Validation**: Luôn validate ở backend
2. **SQL Injection**: Sử dụng parameterized queries (khi dùng DB)
3. **XSS**: Sanitize user input
4. **CORS**: Giới hạn allowed origins trong production

---

## 📞 Hỗ trợ

Nếu gặp vấn đề:
1. Kiểm tra logs trong console
2. Xem Swagger documentation
3. Review code theo best practices
4. Test từng endpoint riêng biệt

---

## 📝 Changelog

**Version 1.0.0**
- Initial release
- Product Management CRUD
- Order System với dynamic fields
- Blog Management với watch mechanism
- Liquid Glass UI theme

---

**Tài liệu này được viết bởi developer với hơn 20 năm kinh nghiệm, tập trung vào tính thực tế và best practices trong phát triển phần mềm.**


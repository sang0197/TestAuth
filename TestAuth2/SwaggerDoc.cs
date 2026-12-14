namespace TestAuth2
{
    public class SwaggerDoc
    {
        // Swagger la gi?
        // Swagger là một công cụ mã nguồn mở giúp tạo ra tài liệu API tự động và cung cấp giao diện người dùng để kiểm thử các endpoint của API.
        // Nó giúp các nhà phát triển hiểu rõ hơn về cách sử dụng API, các tham số đầu vào, đầu ra và các lỗi có thể xảy ra.

        // Mot so khai niem can nam bat
        // OpenAPI Specification (OAS): Là một tiêu chuẩn định nghĩa cách mô tả API RESTful. Swagger sử dụng OAS để tạo ra tài liệu API.
        // Swagger: Là một bộ công cụ bao gồm Swagger UI, Swagger Editor và Swagger Codegen, giúp tạo ra tài liệu API từ OAS.
        // Swagger UI: Là một giao diện người dùng trực quan giúp hiển thị tài liệu API và cung cấp khả năng kiểm thử các endpoint của API.
        // Swashbuckle: Là một thư viện .NET giúp tích hợp Swagger vào các ứng dụng ASP.NET Core, tạo ra tài liệu API tự động và cung cấp Swagger UI.

        // NSwag: Là một thư viện .NET khác giúp tích hợp Swagger vào các ứng dụng ASP.NET Core, cung cấp khả năng tạo ra tài liệu API và Swagger UI.
        // Scalar: Giao diện tài liệu API tương tác, thay thế cho Swagger UI, giúp người dùng kiểm thử các endpoint của API một cách trực quan và dễ dàng hơn.

        // Ứng dụng của Swagger trong phát triển API
        // Tài liệu API tự động: Swagger giúp tạo ra tài liệu API tự động từ mã nguồn, giúp các nhà phát triển hiểu rõ hơn về cách sử dụng API.
        // Kiểm thử API: Swagger UI cung cấp giao diện người dùng trực quan giúp kiểm thử các endpoint của API một cách dễ dàng.
        // Tích hợp với các công cụ khác: Swagger có thể tích hợp với các công cụ khác như Postman, giúp kiểm thử API một cách hiệu quả hơn.
        // Làm cơ sở kiểm tra tính nhất quán giữa các tài liệu và API thực tế

        // Phân biệt cách sử dụng của Swagger theo phiên bản .net
        // Với các bản .net 8 trở xuống (6, 7, 8), Swagger được tích hợp thông qua thư viện Swashbuckle.AspNetCore.
        // Bạn cần thêm các dịch vụ Swagger vào phương thức ConfigureServices trong Startup.cs và cấu hình Swagger UI trong phương thức Configure.

        // Với các bản .net 9 trở lên, Swagger được tích hợp trực tiếp vào ASP.NET Core mà không cần sử dụng thư viện bên ngoài.
        // Bạn có thể thêm các dịch vụ Swagger vào phương thức Main trong Program.cs và cấu hình Swagger UI trực tiếp trong đó.

        // Mot so XML Tag can biet
        // summary: Mô tả ngắn gọn về một phương thức, lớp hoặc thuộc tính.
        // param: Mô tả về một tham số của phương thức.
        // returns: Mô tả về giá trị trả về của phương thức.
        // response: Mô tả chi tiết giá trị trả về cho từng trường hợp
        // remarks: Cung cấp thông tin chi tiết hơn về một phương thức, lớp hoặc thuộc tính.
        // example: Cung cấp ví dụ về cách sử dụng một phương thức, lớp hoặc thuộc tính.
        // see: Liên kết đến một phương thức, lớp hoặc thuộc tính khác để tham khảo.
        // exception: Mô tả các ngoại lệ có thể xảy ra khi gọi một phương thức.
        // code: Hiển thị một đoạn mã ví dụ trong tài liệu.
        // deprecated: Chỉ ra rằng một phương thức, lớp hoặc thuộc tính đã lỗi thời và không nên sử dụng nữa.
        

        // Mot so attribute tuong ung voi XML Tag
        // EndpointSummary = summary
        // EndpointDescription = remarks
        // ProducesResponseType = response
        // Obsolete = deprecated

        // Mot so attribute khac
        // Consumes: Xác định kiểu dữ liệu truyền lên
        // ApiExplorerSettings(IgnoreApi = true): Ẩn Api khỏi Swagger
        // EndpointName: Đặt tên API
        // Tags: Nhóm Api vào một group
    }
}

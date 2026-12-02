# Phần 2 — Web server

## 2.1 Reverse proxy

Cấu hình `nginx/eduhub.conf` chuyển tiếp các request `/api/...` tới `upstream eduhub_api`, đồng thời gắn `Host`, `X-Real-IP`, `X-Forwarded-For`, `X-Forwarded-Proto`. Ở phía API, `UseForwardedHeaders()` được đặt đầu pipeline để cập nhật lại IP thật của client.

```bash
curl -s http://localhost:8080/api/v1/whoami
# {"instance":"api1","remoteIp":"::ffff:172.18.0.1","scheme":"http"}
```

**Giải thích `remoteIp`:** Khi chưa bật `UseForwardedHeaders()`, API chỉ thấy IP của container Nginx vì Nginx là bên mở kết nối TCP trực tiếp tới `api1`/`api2`. Sau khi cấu hình `ForwardedHeadersOptions` (xoá `KnownIPNetworks`/`KnownProxies` cho mạng Docker động), API đọc `X-Forwarded-For` do Nginx thêm vào nên `remoteIp` phản ánh đúng địa chỉ IP của client gửi request qua cổng 8080 (và giả mạo header `X-Forwarded-For` từ client bị bỏ qua nhờ `ForwardLimit = 1`).

## 2.2 Load balancing

```text
for i in 1 2 3 4 5 6; do
  curl -s -D - -o /dev/null http://localhost:8080/api/v1/courses/1/registrations | grep -i x-instance
done

X-Instance: api1
X-Instance: api2
X-Instance: api1
X-Instance: api2
X-Instance: api1
X-Instance: api2
```

**Vì sao API phải stateless thì mới chia tải được?**  
Khi có nhiều instance (`api1`, `api2`), các request liên tiếp của cùng một người dùng sẽ được Nginx phân phối luân phiên sang các container khác nhau. Nếu API lưu session hay trạng thái người dùng trong RAM riêng của từng instance thì request kế tiếp rơi vào instance khác sẽ bị mất phiên hoặc sai lệch dữ liệu. Khi API thiết kế stateless (mọi dữ liệu bền vững lưu chung ở PostgreSQL/Redis hoặc token tự chứa thông tin), mọi instance đều xử lý được mọi request như nhau và có thể mở rộng ngang dễ dàng.

## 2.3 File tĩnh và IIS

IIS (Internet Information Services) là web server chính thức trên hệ điều hành Windows Server của Microsoft, thường được lựa chọn thay cho Nginx khi doanh nghiệp vận hành hạ tầng Windows nội bộ, cần tích hợp sâu với Windows Authentication (Active Directory) hoặc quản trị tập trung qua IIS Manager. Để chạy ứng dụng ASP.NET Core trên IIS, máy chủ cần cài **.NET Hosting Bundle**, trong đó bao gồm runtime .NET và **ASP.NET Core Module (ANCM)**. ANCM đóng vai trò cầu nối nhận request từ IIS rồi chuyển vào ứng dụng ASP.NET Core. Ở chế độ **in-process**, ứng dụng .NET chạy trực tiếp bên trong tiến trình `w3wp.exe` của IIS qua IISHttpServer nên độ trễ thấp hơn; còn ở chế độ **out-of-process**, IIS đóng vai trò reverse proxy chuyển request sang máy chủ Kestrel chạy ở tiến trình `dotnet` tách biệt.

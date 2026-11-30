namespace EduHub.Api;

public static class DashboardHtml
{
    public static string GetHtml()
    {
        return """
<!DOCTYPE html>
<html lang="vi" class="dark">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>EduHub Mini — Developer Portal & API Explorer</title>
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&family=JetBrains+Mono:wght@400;500;600&display=swap" rel="stylesheet">
  <script src="https://cdn.tailwindcss.com"></script>
  <script>
    tailwind.config = {
      darkMode: 'class',
      theme: {
        extend: {
          fontFamily: {
            sans: ['"Plus Jakarta Sans"', 'sans-serif'],
            mono: ['"JetBrains Mono"', 'monospace'],
          },
          colors: {
            brand: {
              50: '#eef2ff',
              100: '#e0e7ff',
              500: '#6366f1',
              600: '#4f46e5',
              700: '#4338ca',
            }
          }
        }
      }
    }
  </script>
  <style>
    body { font-family: 'Plus Jakarta Sans', sans-serif; }
    code, pre { font-family: 'JetBrains Mono', monospace; }
    .glass-card {
      background: rgba(30, 41, 59, 0.7);
      backdrop-filter: blur(12px);
      border: 1px solid rgba(255, 255, 255, 0.08);
    }
    .custom-scroll::-webkit-scrollbar { width: 6px; height: 6px; }
    .custom-scroll::-webkit-scrollbar-thumb { background: rgba(148, 163, 184, 0.2); border-radius: 9999px; }
    .custom-scroll::-webkit-scrollbar-thumb:hover { background: rgba(148, 163, 184, 0.4); }
  </style>
</head>
<body class="bg-slate-950 text-slate-100 min-h-screen antialiased selection:bg-indigo-500 selection:text-white">

  <!-- Header -->
  <header class="border-b border-slate-800/80 bg-slate-900/60 backdrop-blur sticky top-0 z-50">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between">
      <div class="flex items-center gap-3">
        <div class="w-10 h-10 rounded-xl bg-gradient-to-tr from-indigo-600 to-sky-500 flex items-center justify-center font-black text-xl shadow-lg shadow-indigo-500/20">
          E
        </div>
        <div>
          <div class="flex items-center gap-2">
            <span class="font-bold text-lg tracking-tight bg-clip-text text-transparent bg-gradient-to-r from-white to-slate-300">EduHub Mini</span>
            <span class="px-2 py-0.5 text-[11px] font-semibold tracking-wider rounded-md bg-indigo-500/10 text-indigo-400 border border-indigo-500/20">API PORTAL v1.0</span>
          </div>
          <p class="text-xs text-slate-400">IN4533 — Lập trình Back End · Đại học Đồng Tháp</p>
        </div>
      </div>

      <div class="flex items-center gap-3">
        <a href="/swagger" target="_blank" class="flex items-center gap-2 px-3 py-1.5 rounded-lg text-xs font-semibold bg-emerald-500/10 text-emerald-400 border border-emerald-500/20 hover:bg-emerald-500/20 transition-all">
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/></svg>
          Swagger UI Docs
        </a>
        <div id="dbBadge" class="hidden sm:flex items-center gap-2 px-3 py-1.5 rounded-lg text-xs bg-slate-800 text-slate-300 border border-slate-700">
          <span class="w-2 h-2 rounded-full bg-emerald-400 animate-pulse"></span>
          <span id="dbBadgeText">Database: <strong>Active</strong></span>
        </div>
      </div>
    </div>
  </header>

  <!-- Sub Header / Student Info -->
  <div class="bg-gradient-to-r from-indigo-950/40 via-slate-900/60 to-slate-950 border-b border-slate-800">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex flex-wrap items-center justify-between gap-4">
      <div class="flex items-center gap-4 text-sm">
        <div class="flex items-center gap-2">
          <span class="text-slate-400">Sinh viên:</span>
          <span class="font-semibold text-white">Bùi Trung Tín</span>
        </div>
        <div class="h-3 w-px bg-slate-700"></div>
        <div class="flex items-center gap-2">
          <span class="text-slate-400">MSSV:</span>
          <span class="font-mono px-2 py-0.5 rounded bg-slate-800 text-sky-400 font-semibold text-xs border border-slate-700">0024416184</span>
        </div>
        <div class="h-3 w-px bg-slate-700 hidden sm:block"></div>
        <div class="hidden sm:flex items-center gap-2">
          <span class="text-slate-400">Giảng viên:</span>
          <span class="text-slate-300">ThS. Nguyễn Tuấn Kiệt</span>
        </div>
      </div>
      <div class="flex items-center gap-2 text-xs text-slate-400 font-mono">
        <span class="px-2 py-1 rounded bg-slate-900 border border-slate-800">RFC 9457 Problem Details</span>
        <span class="px-2 py-1 rounded bg-slate-900 border border-slate-800">.NET 8 Minimal API</span>
      </div>
    </div>
  </div>

  <main class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-8">
    
    <!-- Stats Grid -->
    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4" id="statsGrid">
      <div class="glass-card rounded-2xl p-5 relative overflow-hidden">
        <div class="text-xs font-semibold uppercase tracking-wider text-slate-400">Khóa học (Courses)</div>
        <div class="mt-2 text-3xl font-extrabold text-white" id="countCourses">--</div>
        <div class="mt-1 text-xs text-slate-400">Đã thiết lập sức chứa tối đa</div>
        <div class="absolute -right-4 -bottom-4 w-16 h-16 bg-indigo-500/10 rounded-full blur-xl"></div>
      </div>
      <div class="glass-card rounded-2xl p-5 relative overflow-hidden">
        <div class="text-xs font-semibold uppercase tracking-wider text-slate-400">Thành viên (Members)</div>
        <div class="mt-2 text-3xl font-extrabold text-sky-400" id="countMembers">--</div>
        <div class="mt-1 text-xs text-slate-400">Đã đăng ký tài khoản EduHub</div>
        <div class="absolute -right-4 -bottom-4 w-16 h-16 bg-sky-500/10 rounded-full blur-xl"></div>
      </div>
      <div class="glass-card rounded-2xl p-5 relative overflow-hidden">
        <div class="text-xs font-semibold uppercase tracking-wider text-slate-400">Phiếu đăng ký (Registrations)</div>
        <div class="mt-2 text-3xl font-extrabold text-emerald-400" id="countRegistrations">--</div>
        <div class="mt-1 text-xs text-slate-400">Bao gồm 3 trạng thái</div>
        <div class="absolute -right-4 -bottom-4 w-16 h-16 bg-emerald-500/10 rounded-full blur-xl"></div>
      </div>
      <div class="glass-card rounded-2xl p-5 relative overflow-hidden">
        <div class="text-xs font-semibold uppercase tracking-wider text-slate-400">Trạng thái CSDL (Database)</div>
        <div class="mt-2 text-2xl font-bold text-teal-400 flex items-center gap-2">
          <span class="w-2.5 h-2.5 rounded-full bg-teal-400"></span>
          PostgreSQL 18
        </div>
        <div class="mt-1 text-xs text-slate-400">localhost:5432 / eduhub</div>
      </div>
    </div>

    <!-- Main Navigation Tabs -->
    <div class="flex items-center gap-2 border-b border-slate-800 pb-2 overflow-x-auto">
      <button onclick="switchTab('explorer')" id="tabBtn-explorer" class="px-4 py-2 text-sm font-semibold rounded-lg bg-indigo-600 text-white shadow-lg shadow-indigo-600/30 flex items-center gap-2">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z"/></svg>
        Interactive API Explorer
      </button>
      <button onclick="switchTab('tables')" id="tabBtn-tables" class="px-4 py-2 text-sm font-semibold rounded-lg text-slate-400 hover:text-white hover:bg-slate-800 transition flex items-center gap-2">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 7v10c0 2 1.5 3 3.5 3h9c2 0 3.5-1 3.5-3V7c0-2-1.5-3-3.5-3h-9C5.5 4 4 5 4 7z"/></svg>
        Live Database Viewer
      </button>
      <button onclick="switchTab('queries')" id="tabBtn-queries" class="px-4 py-2 text-sm font-semibold rounded-lg text-slate-400 hover:text-white hover:bg-slate-800 transition flex items-center gap-2">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 9l3 3-3 3m5 0h3M5 20h14a2 2 0 002-2V6a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"/></svg>
        SQL Queries Test (a, b, c)
      </button>
    </div>

    <!-- TAB 1: API Explorer -->
    <div id="tab-explorer" class="space-y-6">
      
      <!-- 4 Endpoints Accordion / Cards -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">

        <!-- Card 1: GET Registrations -->
        <div class="glass-card rounded-2xl p-6 flex flex-col justify-between">
          <div>
            <div class="flex items-center justify-between mb-4">
              <div class="flex items-center gap-2">
                <span class="px-2.5 py-1 text-xs font-bold rounded-md bg-blue-500/20 text-blue-400 border border-blue-500/30 font-mono">GET</span>
                <span class="font-mono text-sm font-medium text-slate-200">/api/v1/courses/{courseId}/registrations</span>
              </div>
              <span class="text-xs text-slate-400 font-semibold">200 OK</span>
            </div>
            <p class="text-xs text-slate-400 mb-4">Lấy danh sách các phiếu đăng ký thuộc về một khóa học theo mã `courseId`.</p>
            
            <div class="space-y-3">
              <label class="block text-xs font-semibold text-slate-300">Chọn Khóa học:</label>
              <select id="getCourseSelect" class="w-full bg-slate-900 border border-slate-700 rounded-xl px-3 py-2 text-sm text-slate-200 focus:outline-none focus:ring-2 focus:ring-indigo-500">
                <option value="1">1 — Lập trình Back End với .NET & PostgreSQL</option>
                <option value="2">2 — Lập trình Front End với React & TypeScript</option>
                <option value="3">3 — Nhập môn Trí tuệ Nhân tạo & Machine Learning</option>
                <option value="4">4 — Thiết kế Giao diện Trải nghiệm Người dùng UI/UX</option>
                <option value="999">999 — (Khóa học không tồn tại để test 404)</option>
              </select>
            </div>
          </div>

          <div class="mt-6 flex items-center justify-between pt-4 border-t border-slate-800">
            <button onclick="runGetRegistrations()" class="px-4 py-2 bg-blue-600 hover:bg-blue-500 text-white rounded-xl text-xs font-semibold flex items-center gap-2 shadow-lg shadow-blue-600/30 transition">
              <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M14.752 11.168l-3.197-2.132A1 1 0 0010 9.87v4.263a1 1 0 001.555.832l3.197-2.132a1 1 0 000-1.664z"/></svg>
              Gửi yêu cầu GET
            </button>
            <span class="text-[11px] text-slate-500 font-mono">Accept: application/json</span>
          </div>
        </div>

        <!-- Card 2: POST Create Registration -->
        <div class="glass-card rounded-2xl p-6 flex flex-col justify-between">
          <div>
            <div class="flex items-center justify-between mb-4">
              <div class="flex items-center gap-2">
                <span class="px-2.5 py-1 text-xs font-bold rounded-md bg-emerald-500/20 text-emerald-400 border border-emerald-500/30 font-mono">POST</span>
                <span class="font-mono text-sm font-medium text-slate-200">/api/v1/courses/{courseId}/registrations</span>
              </div>
              <span class="text-xs text-slate-400 font-semibold">201 / 409</span>
            </div>
            <p class="text-xs text-slate-400 mb-4">Tạo phiếu đăng ký mới (Bắt lỗi trùng lặp UNIQUE -> Trả về RFC 9457 Problem Details 409 Conflict).</p>
            
            <div class="grid grid-cols-2 gap-3">
              <div>
                <label class="block text-xs font-semibold text-slate-300 mb-1">Mã khóa học (courseId):</label>
                <select id="postCourseSelect" class="w-full bg-slate-900 border border-slate-700 rounded-xl px-3 py-2 text-sm text-slate-200 focus:ring-2 focus:ring-indigo-500">
                  <option value="1">1 — Back End</option>
                  <option value="2">2 — Front End</option>
                  <option value="3">3 — AI & ML</option>
                  <option value="4" selected>4 — UI/UX</option>
                </select>
              </div>
              <div>
                <label class="block text-xs font-semibold text-slate-300 mb-1">Thành viên (memberId):</label>
                <select id="postMemberSelect" class="w-full bg-slate-900 border border-slate-700 rounded-xl px-3 py-2 text-sm text-slate-200 focus:ring-2 focus:ring-indigo-500">
                  <option value="1">1 — Bùi Trung Tín</option>
                  <option value="2">2 — Nguyễn Văn An</option>
                  <option value="3">3 — Trần Thị Bích</option>
                  <option value="4">4 — Lê Hoàng Nam</option>
                  <option value="5" selected>5 — Phạm Thuỳ Dung</option>
                </select>
              </div>
            </div>
          </div>

          <div class="mt-6 flex items-center justify-between pt-4 border-t border-slate-800">
            <button onclick="runPostRegistration()" class="px-4 py-2 bg-emerald-600 hover:bg-emerald-500 text-white rounded-xl text-xs font-semibold flex items-center gap-2 shadow-lg shadow-emerald-600/30 transition">
              <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"/></svg>
              Gửi yêu cầu POST
            </button>
            <span class="text-[11px] text-amber-400/80 font-mono">Thử chọn (1, 1) để test 409!</span>
          </div>
        </div>

        <!-- Card 3: PUT Update Status -->
        <div class="glass-card rounded-2xl p-6 flex flex-col justify-between">
          <div>
            <div class="flex items-center justify-between mb-4">
              <div class="flex items-center gap-2">
                <span class="px-2.5 py-1 text-xs font-bold rounded-md bg-amber-500/20 text-amber-400 border border-amber-500/30 font-mono">PUT</span>
                <span class="font-mono text-sm font-medium text-slate-200">/api/v1/registrations/{id}/status</span>
              </div>
              <span class="text-xs text-slate-400 font-semibold">200 OK</span>
            </div>
            <p class="text-xs text-slate-400 mb-4">Xác nhận hoặc chuyển đổi trạng thái phiếu đăng ký (`pending`, `confirmed`, `cancelled`).</p>
            
            <div class="grid grid-cols-2 gap-3">
              <div>
                <label class="block text-xs font-semibold text-slate-300 mb-1">Mã phiếu (id):</label>
                <input type="number" id="putIdInput" value="2" min="1" class="w-full bg-slate-900 border border-slate-700 rounded-xl px-3 py-2 text-sm text-slate-200">
              </div>
              <div>
                <label class="block text-xs font-semibold text-slate-300 mb-1">Trạng thái mới:</label>
                <select id="putStatusSelect" class="w-full bg-slate-900 border border-slate-700 rounded-xl px-3 py-2 text-sm text-slate-200">
                  <option value="confirmed" selected>confirmed (Xác nhận)</option>
                  <option value="pending">pending (Chờ xử lý)</option>
                  <option value="cancelled">cancelled (Hủy)</option>
                </select>
              </div>
            </div>
          </div>

          <div class="mt-6 flex items-center justify-between pt-4 border-t border-slate-800">
            <button onclick="runPutStatus()" class="px-4 py-2 bg-amber-600 hover:bg-amber-500 text-white rounded-xl text-xs font-semibold flex items-center gap-2 shadow-lg shadow-amber-600/30 transition">
              <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"/></svg>
              Gửi yêu cầu PUT
            </button>
            <span class="text-[11px] text-slate-500 font-mono">Content-Type: json</span>
          </div>
        </div>

        <!-- Card 4: DELETE Cancel Registration -->
        <div class="glass-card rounded-2xl p-6 flex flex-col justify-between">
          <div>
            <div class="flex items-center justify-between mb-4">
              <div class="flex items-center gap-2">
                <span class="px-2.5 py-1 text-xs font-bold rounded-md bg-rose-500/20 text-rose-400 border border-rose-500/30 font-mono">DELETE</span>
                <span class="font-mono text-sm font-medium text-slate-200">/api/v1/registrations/{id}</span>
              </div>
              <span class="text-xs text-slate-400 font-semibold">200 OK</span>
            </div>
            <p class="text-xs text-slate-400 mb-4">Hủy phiếu đăng ký khoá học theo chuẩn REST (chuyển sang trạng thái `cancelled`).</p>
            
            <div>
              <label class="block text-xs font-semibold text-slate-300 mb-1">Mã phiếu cần huỷ (id):</label>
              <input type="number" id="deleteIdInput" value="2" min="1" class="w-full bg-slate-900 border border-slate-700 rounded-xl px-3 py-2 text-sm text-slate-200">
            </div>
          </div>

          <div class="mt-6 flex items-center justify-between pt-4 border-t border-slate-800">
            <button onclick="runDeleteRegistration()" class="px-4 py-2 bg-rose-600 hover:bg-rose-500 text-white rounded-xl text-xs font-semibold flex items-center gap-2 shadow-lg shadow-rose-600/30 transition">
              <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"/></svg>
              Gửi yêu cầu DELETE
            </button>
            <span class="text-[11px] text-slate-500 font-mono">RESTful standard</span>
          </div>
        </div>

      </div>

      <!-- Live Response Console -->
      <div class="glass-card rounded-2xl overflow-hidden border border-slate-700">
        <div class="bg-slate-900 px-5 py-3 border-b border-slate-800 flex items-center justify-between">
          <div class="flex items-center gap-3">
            <span class="text-xs font-bold text-slate-300 uppercase tracking-wider flex items-center gap-2">
              <span class="w-2 h-2 rounded-full bg-indigo-400"></span>
              Console Phản Hồi (Live HTTP Response)
            </span>
            <span id="responseStatusBadge" class="hidden px-2 py-0.5 rounded text-[11px] font-mono font-bold"></span>
            <span id="responseDuration" class="text-xs text-slate-400 font-mono"></span>
          </div>
          <button onclick="clearConsole()" class="text-xs text-slate-400 hover:text-white transition">Xóa trắng</button>
        </div>
        <div class="p-5 bg-slate-950 font-mono text-xs overflow-x-auto custom-scroll min-h-[160px] max-h-[350px]">
          <pre id="responseOutput" class="text-slate-300 leading-relaxed">// Chọn một endpoint ở trên và nhấn nút thực thi để xem kết quả trực tiếp tại đây...</pre>
        </div>
      </div>

    </div>

    <!-- TAB 2: Live Database Viewer -->
    <div id="tab-tables" class="hidden space-y-6">
      <div class="flex items-center justify-between">
        <div>
          <h3 class="text-lg font-bold text-white">Dữ Liệu Trực Tiếp Trong PostgreSQL</h3>
          <p class="text-xs text-slate-400">Bấm nút "Làm mới dữ liệu" để tải lại thông tin mới nhất từ cơ sở dữ liệu `eduhub`.</p>
        </div>
        <button onclick="loadAllTables()" class="px-3.5 py-1.5 bg-slate-800 hover:bg-slate-700 border border-slate-700 rounded-xl text-xs font-semibold text-slate-200 flex items-center gap-2">
          <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"/></svg>
          Làm mới dữ liệu
        </button>
      </div>

      <!-- Registrations Table -->
      <div class="glass-card rounded-2xl overflow-hidden">
        <div class="px-5 py-3.5 bg-slate-900/80 border-b border-slate-800 flex items-center justify-between">
          <span class="font-bold text-sm text-slate-200 flex items-center gap-2">
            <span class="w-2 h-2 rounded-full bg-emerald-400"></span> Bảng `registrations` (Phiếu đăng ký)
          </span>
          <span class="text-xs text-slate-400 font-mono" id="regCountLabel">0 bản ghi</span>
        </div>
        <div class="overflow-x-auto">
          <table class="w-full text-left text-xs">
            <thead class="bg-slate-900/40 text-slate-400 uppercase font-semibold border-b border-slate-800">
              <tr>
                <th class="px-4 py-3">ID</th>
                <th class="px-4 py-3">Thành viên (Member)</th>
                <th class="px-4 py-3">Khóa học (Course)</th>
                <th class="px-4 py-3">Trạng thái (Status)</th>
                <th class="px-4 py-3">Thời gian tạo</th>
              </tr>
            </thead>
            <tbody id="registrationsTableBody" class="divide-y divide-slate-800/60 font-mono text-slate-300">
              <tr><td colspan="5" class="px-4 py-6 text-center text-slate-500">Đang tải dữ liệu...</td></tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Grid for Courses & Members Tables -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
        
        <!-- Courses Table -->
        <div class="glass-card rounded-2xl overflow-hidden">
          <div class="px-5 py-3.5 bg-slate-900/80 border-b border-slate-800 font-bold text-sm text-slate-200 flex items-center gap-2">
            <span class="w-2 h-2 rounded-full bg-indigo-400"></span> Bảng `courses` (Khóa học)
          </div>
          <div class="overflow-x-auto">
            <table class="w-full text-left text-xs">
              <thead class="bg-slate-900/40 text-slate-400 uppercase font-semibold border-b border-slate-800">
                <tr>
                  <th class="px-4 py-3">ID</th>
                  <th class="px-4 py-3">Tên khóa học</th>
                  <th class="px-4 py-3 text-right">Sức chứa</th>
                  <th class="px-4 py-3 text-right">Đã ĐK</th>
                </tr>
              </thead>
              <tbody id="coursesTableBody" class="divide-y divide-slate-800/60 font-mono text-slate-300">
                <tr><td colspan="4" class="px-4 py-6 text-center text-slate-500">Đang tải...</td></tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- Members Table -->
        <div class="glass-card rounded-2xl overflow-hidden">
          <div class="px-5 py-3.5 bg-slate-900/80 border-b border-slate-800 font-bold text-sm text-slate-200 flex items-center gap-2">
            <span class="w-2 h-2 rounded-full bg-sky-400"></span> Bảng `members` (Thành viên)
          </div>
          <div class="overflow-x-auto">
            <table class="w-full text-left text-xs">
              <thead class="bg-slate-900/40 text-slate-400 uppercase font-semibold border-b border-slate-800">
                <tr>
                  <th class="px-4 py-3">ID</th>
                  <th class="px-4 py-3">Họ tên</th>
                  <th class="px-4 py-3">Email</th>
                </tr>
              </thead>
              <tbody id="membersTableBody" class="divide-y divide-slate-800/60 font-mono text-slate-300">
                <tr><td colspan="3" class="px-4 py-6 text-center text-slate-500">Đang tải...</td></tr>
              </tbody>
            </table>
          </div>
        </div>

      </div>

    </div>

    <!-- TAB 3: SQL Queries Runner -->
    <div id="tab-queries" class="hidden space-y-6">
      <div class="glass-card rounded-2xl p-6">
        <h3 class="text-lg font-bold text-white mb-1">Kiểm Thử 3 Câu Truy Vấn SQL (sql/03-queries.sql)</h3>
        <p class="text-xs text-slate-400 mb-6">Thực thi trực tiếp 3 truy vấn của đề bài trên PostgreSQL để xem kết quả phân tích dữ liệu.</p>

        <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
          <button onclick="runQuery('a')" class="p-4 rounded-xl bg-slate-900 hover:bg-slate-800 border border-slate-700/80 text-left transition group">
            <div class="text-xs font-bold text-indigo-400 uppercase tracking-wider mb-1">Truy vấn (a)</div>
            <div class="text-sm font-semibold text-white group-hover:text-indigo-300 transition">Phiếu đã Confirmed</div>
            <p class="text-xs text-slate-400 mt-1">Lấy họ tên thành viên và tên khóa học của phiếu confirmed, sắp xếp A-Z.</p>
          </button>

          <button onclick="runQuery('b')" class="p-4 rounded-xl bg-slate-900 hover:bg-slate-800 border border-slate-700/80 text-left transition group">
            <div class="text-xs font-bold text-emerald-400 uppercase tracking-wider mb-1">Truy vấn (b) — LEFT JOIN</div>
            <div class="text-sm font-semibold text-white group-hover:text-emerald-300 transition">Số phiếu từng khóa</div>
            <p class="text-xs text-slate-400 mt-1">Đếm số phiếu của từng khóa học, kể cả khóa chưa có phiếu nào (0 phiếu).</p>
          </button>

          <button onclick="runQuery('c')" class="p-4 rounded-xl bg-slate-900 hover:bg-slate-800 border border-slate-700/80 text-left transition group">
            <div class="text-xs font-bold text-amber-400 uppercase tracking-wider mb-1">Truy vấn (c)</div>
            <div class="text-sm font-semibold text-white group-hover:text-amber-300 transition">Chưa ĐK khóa nào</div>
            <p class="text-xs text-slate-400 mt-1">Tìm các thành viên chưa có bất kỳ phiếu đăng ký khóa học nào.</p>
          </button>
        </div>

        <div class="mt-6 rounded-xl overflow-hidden border border-slate-800 bg-slate-950 p-4 font-mono text-xs">
          <div class="flex items-center justify-between text-slate-400 pb-2 mb-2 border-b border-slate-800">
            <span id="queryTitle" class="font-bold text-slate-300">// Chọn một truy vấn ở trên để chạy...</span>
            <span id="queryRows" class="text-xs"></span>
          </div>
          <div id="queryResultContainer" class="overflow-x-auto text-slate-300">
            <pre class="text-slate-500">// Kết quả truy vấn sẽ hiển thị ở đây...</pre>
          </div>
        </div>
      </div>
    </div>

  </main>

  <footer class="mt-16 border-t border-slate-800/80 py-8 bg-slate-950 text-center text-xs text-slate-500 space-y-2">
    <p>EduHub Mini · Hệ thống quản lý thành viên & khóa học · Đại học Đồng Tháp</p>
    <p>Sinh viên: <strong>Bùi Trung Tín</strong> · MSSV: <strong>0024416184</strong> · Hướng dẫn: <strong>ThS. Nguyễn Tuấn Kiệt</strong></p>
  </footer>

  <script>
    function switchTab(tab) {
      ['explorer', 'tables', 'queries'].forEach(t => {
        document.getElementById('tab-' + t).classList.add('hidden');
        document.getElementById('tabBtn-' + t).className = 'px-4 py-2 text-sm font-semibold rounded-lg text-slate-400 hover:text-white hover:bg-slate-800 transition flex items-center gap-2';
      });
      document.getElementById('tab-' + tab).classList.remove('hidden');
      document.getElementById('tabBtn-' + tab).className = 'px-4 py-2 text-sm font-semibold rounded-lg bg-indigo-600 text-white shadow-lg shadow-indigo-600/30 flex items-center gap-2';

      if (tab === 'tables') {
        loadAllTables();
      }
    }

    async function loadStats() {
      try {
        const res = await fetch('/api/v1/stats');
        if (res.ok) {
          const data = await res.json();
          document.getElementById('countCourses').innerText = data.coursesCount;
          document.getElementById('countMembers').innerText = data.membersCount;
          document.getElementById('countRegistrations').innerText = data.registrationsCount;
          if (data.isPostgresConnected) {
            document.getElementById('dbBadgeText').innerHTML = 'PostgreSQL: <strong>Connected</strong>';
          } else {
            document.getElementById('dbBadgeText').innerHTML = 'Database: <strong>Active</strong>';
          }
        }
      } catch (e) {
        console.error(e);
      }
    }

    async function loadAllTables() {
      try {
        // Registrations
        const resReg = await fetch('/api/v1/registrations');
        if (resReg.ok) {
          const data = await resReg.json();
          document.getElementById('regCountLabel').innerText = `${data.length} bản ghi`;
          const tbody = document.getElementById('registrationsTableBody');
          tbody.innerHTML = data.map(r => {
            let badgeClass = 'bg-amber-500/10 text-amber-400 border border-amber-500/20';
            if (r.status === 'confirmed') badgeClass = 'bg-emerald-500/10 text-emerald-400 border border-emerald-500/20';
            else if (r.status === 'cancelled') badgeClass = 'bg-rose-500/10 text-rose-400 border border-rose-500/20';

            return `<tr>
              <td class="px-4 py-2.5 font-bold text-slate-400">#${r.id}</td>
              <td class="px-4 py-2.5 text-white font-sans font-medium">${r.memberName} <span class="text-xs text-slate-500 font-mono">(${r.memberEmail})</span></td>
              <td class="px-4 py-2.5 font-sans">${r.courseTitle || 'ID: ' + r.courseId}</td>
              <td class="px-4 py-2.5"><span class="px-2 py-0.5 rounded text-[11px] font-semibold ${badgeClass}">${r.status}</span></td>
              <td class="px-4 py-2.5 text-slate-500 text-[11px]">${new Date(r.registeredAt).toLocaleString('vi-VN')}</td>
            </tr>`;
          }).join('');
        }

        // Courses
        const resCourse = await fetch('/api/v1/courses');
        if (resCourse.ok) {
          const data = await resCourse.json();
          const tbody = document.getElementById('coursesTableBody');
          tbody.innerHTML = data.map(c => `<tr>
            <td class="px-4 py-2.5 font-bold text-slate-400">#${c.id}</td>
            <td class="px-4 py-2.5 text-white font-sans font-medium">${c.title}</td>
            <td class="px-4 py-2.5 text-right text-slate-400">${c.capacity}</td>
            <td class="px-4 py-2.5 text-right text-emerald-400 font-bold">${c.registrationsCount || 0}</td>
          </tr>`).join('');
        }

        // Members
        const resMember = await fetch('/api/v1/members');
        if (resMember.ok) {
          const data = await resMember.json();
          const tbody = document.getElementById('membersTableBody');
          tbody.innerHTML = data.map(m => `<tr>
            <td class="px-4 py-2.5 font-bold text-slate-400">#${m.id}</td>
            <td class="px-4 py-2.5 text-white font-sans font-medium">${m.fullName}</td>
            <td class="px-4 py-2.5 text-slate-400">${m.email}</td>
          </tr>`).join('');
        }
      } catch (e) {
        console.error(e);
      }
    }

    function showOutput(status, duration, json) {
      const badge = document.getElementById('responseStatusBadge');
      badge.classList.remove('hidden');
      badge.innerText = `${status}`;
      if (status >= 200 && status < 300) {
        badge.className = 'px-2 py-0.5 rounded text-[11px] font-mono font-bold bg-emerald-500/20 text-emerald-400 border border-emerald-500/30';
      } else if (status === 409) {
        badge.className = 'px-2 py-0.5 rounded text-[11px] font-mono font-bold bg-amber-500/20 text-amber-400 border border-amber-500/30';
      } else {
        badge.className = 'px-2 py-0.5 rounded text-[11px] font-mono font-bold bg-rose-500/20 text-rose-400 border border-rose-500/30';
      }

      document.getElementById('responseDuration').innerText = `${duration}ms`;
      document.getElementById('responseOutput').innerText = JSON.stringify(json, null, 2);
      loadStats();
    }

    function clearConsole() {
      document.getElementById('responseStatusBadge').classList.add('hidden');
      document.getElementById('responseDuration').innerText = '';
      document.getElementById('responseOutput').innerText = '// Console đã được làm sạch.';
    }

    async function runGetRegistrations() {
      const id = document.getElementById('getCourseSelect').value;
      const t0 = performance.now();
      try {
        const res = await fetch(`/api/v1/courses/${id}/registrations`);
        const json = await res.json();
        showOutput(res.status, Math.round(performance.now() - t0), json);
      } catch (e) {
        showOutput(500, Math.round(performance.now() - t0), { error: e.message });
      }
    }

    async function runPostRegistration() {
      const courseId = document.getElementById('postCourseSelect').value;
      const memberId = parseInt(document.getElementById('postMemberSelect').value, 10);
      const t0 = performance.now();
      try {
        const res = await fetch(`/api/v1/courses/${courseId}/registrations`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ memberId })
        });
        const json = await res.json();
        showOutput(res.status, Math.round(performance.now() - t0), json);
      } catch (e) {
        showOutput(500, Math.round(performance.now() - t0), { error: e.message });
      }
    }

    async function runPutStatus() {
      const id = document.getElementById('putIdInput').value;
      const status = document.getElementById('putStatusSelect').value;
      const t0 = performance.now();
      try {
        const res = await fetch(`/api/v1/registrations/${id}/status`, {
          method: 'PUT',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ status })
        });
        const json = await res.json();
        showOutput(res.status, Math.round(performance.now() - t0), json);
      } catch (e) {
        showOutput(500, Math.round(performance.now() - t0), { error: e.message });
      }
    }

    async function runDeleteRegistration() {
      const id = document.getElementById('deleteIdInput').value;
      const t0 = performance.now();
      try {
        const res = await fetch(`/api/v1/registrations/${id}`, {
          method: 'DELETE'
        });
        const json = await res.json();
        showOutput(res.status, Math.round(performance.now() - t0), json);
      } catch (e) {
        showOutput(500, Math.round(performance.now() - t0), { error: e.message });
      }
    }

    async function runQuery(type) {
      try {
        const res = await fetch(`/api/v1/queries/${type}`);
        const data = await res.json();
        const titles = {
          'a': 'Truy vấn (a): Thành viên và khóa học của phiếu confirmed (ORDER BY ho_ten ASC)',
          'b': 'Truy vấn (b): Số phiếu đăng ký của từng khóa học kể cả 0 phiếu (LEFT JOIN)',
          'c': 'Truy vấn (c): Các thành viên chưa đăng ký khóa nào'
        };
        document.getElementById('queryTitle').innerText = titles[type];
        document.getElementById('queryRows').innerText = `${data.length} dòng kết quả`;
        document.getElementById('queryResultContainer').innerHTML = `<pre class="text-emerald-400">${JSON.stringify(data, null, 2)}</pre>`;
      } catch (e) {
        document.getElementById('queryResultContainer').innerText = 'Lỗi thực thi: ' + e.message;
      }
    }

    // Init
    loadStats();
  </script>
</body>
</html>
""";
    }
}

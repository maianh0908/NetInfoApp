using System;
using System.Reflection;
using System.Text; // Thêm thư viện này để hỗ trợ Encoding

// Thiết lập xuất chữ UTF-8 để hiển thị tiếng Việt có dấu không bị lỗi font ?
Console.OutputEncoding = Encoding.UTF8;

Console.Title = "NetInfoApp - System & Runtime Info";

Console.WriteLine("==================================================");
Console.WriteLine("        NETINFOAPP - THÔNG TIN MÔI TRƯỜNG        ");
Console.WriteLine("==================================================");
Console.WriteLine();

// 1. Thông tin phiên bản CLR / .NET
Version clrVersion = Environment.Version;
string assemblyVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "N/A";

Console.WriteLine("[1. PHIÊN BẢN CLR / .NET]");
Console.WriteLine($" - Phiên bản CLR (Environment.Version) : {clrVersion}");
Console.WriteLine($" - Phiên bản Assembly (Reflection)     : {assemblyVersion}");
Console.WriteLine();

// 2. Tên máy tính và Tên người dùng
string machineName = Environment.MachineName;
string userName = Environment.UserName;
string userDomain = Environment.UserDomainName;

Console.WriteLine("[2. HỆ THỐNG & NGƯỜI DÙNG]");
Console.WriteLine($" - Tên máy tính (Machine Name)          : {machineName}");
Console.WriteLine($" - Domain/Tên máy                      : {userDomain}");
Console.WriteLine($" - Tên người dùng (User Name)          : {userName}");
Console.WriteLine();

// 3. Hệ điều hành và Kiến trúc CPU
OperatingSystem osVersion = Environment.OSVersion;
bool is64BitOS = Environment.Is64BitOperatingSystem;
bool is64BitProcess = Environment.Is64BitProcess;

Console.WriteLine("[3. HỆ ĐIỀU HÀNH & KIẾN TRÚC CPU]");
Console.WriteLine($" - Hệ điều hành (OS Version)           : {osVersion}");
Console.WriteLine($" - Hệ điều hành 64-bit                 : {(is64BitOS ? "Yes (64-bit)" : "No (32-bit)")}");
Console.WriteLine($" - Tiến trình ứng dụng đang chạy       : {(is64BitProcess ? "64-bit Process" : "32-bit Process")}");
Console.WriteLine();

// 4. Dung lượng bộ nhớ RAM do GC quản lý
long bytesAllocated = GC.GetTotalMemory(forceFullCollection: false);
double megabytesAllocated = bytesAllocated / (1024.0 * 1024.0);

Console.WriteLine("[4. BỘ NHỚ GARBAGE COLLECTOR (GC)]");
Console.WriteLine($" - Bộ nhớ GC đang quản lý (Bytes)      : {bytesAllocated:N0} bytes");
Console.WriteLine($" - Bộ nhớ GC đang quản lý (MB)         : {megabytesAllocated:F2} MB");
Console.WriteLine($" - Số đợt thu gom rác Gen 0            : {GC.CollectionCount(0)}");
Console.WriteLine();

Console.WriteLine("==================================================");
Console.WriteLine("Nhấn phím bất kỳ để thoát...");
Console.ReadKey();
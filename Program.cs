using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using TruthSocial.Interface;
using TruthSocial.Model;
using TruthSocial.Service;
using TruthSocial.Settings;

namespace TruthSocial
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddDbContext<TruthSocialDbContext>(
    option => option.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn")));
            builder.Services.AddScoped<IFileService, LocalFileService>();
            builder.Services.AddScoped<IPostService, PostService>();
            builder.Services.AddScoped<ICommentService, CommentService>();
            builder.Services.AddSignalR();
            builder.Services.AddControllers();
            builder.Services.Configure<FormOptions>(options =>
            {
                // Đơn vị là Bytes. Ví dụ: 500 MB = 500 * 1024 * 1024
                options.MultipartBodyLengthLimit = 524288000;
            });
            builder.Services.AddDefaultIdentity<User>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<TruthSocialDbContext>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<IEmailSender, EmailSender>();
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddAutoMapper(typeof(Program).Assembly);
            builder.Services.ConfigureApplicationCookie(options =>
            {
                //  Đường dẫn khi chưa đăng nhập (tự nhảy về đây)
                options.LoginPath = "/Identity/Account/Login";

                // Đường dẫn khi không đủ quyền 
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";

                // Thời gian hết hạn Cookie 
                options.ExpireTimeSpan = TimeSpan.FromDays(30);

                // Sliding Expiration: Nếu True, cứ mỗi lần user thao tác, 
                // thời gian hết hạn sẽ được reset lại 30 ngày. 
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
            });
            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    await TruthSocial.Model.DbInitializer.Initialize(services);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Đã xảy ra lỗi khi tạo dữ liệu mẫu (Seeding Data).");
                }
            }
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.MapControllers();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapHub<TruthSocial.Hubs.PostHub>("/postHub");
            app.MapRazorPages();

            app.Run();
        }
    }
}

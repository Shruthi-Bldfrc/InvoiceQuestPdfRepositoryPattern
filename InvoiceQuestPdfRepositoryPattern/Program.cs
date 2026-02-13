
using InvoiceQuestPdfRepositoryPattern.Models.Azure_Blob;
using InvoiceQuestPdfRepositoryPattern.RepositoryLayer.RepositoryDeclaration;
using InvoiceQuestPdfRepositoryPattern.RepositoryLayer.RepositoryImplementations;
using InvoiceQuestPdfRepositoryPattern.ServiceLayer.ServiceDeclaration;
using InvoiceQuestPdfRepositoryPattern.ServiceLayer.ServiceImplementation;
using Microsoft.EntityFrameworkCore;

namespace InvoiceQuestPdfRepositoryPattern
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<Data.AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("QuestdbConnection")));
			builder.Services.Configure<AzureBlobSettings>(builder.Configuration.GetSection("AzureBlobStorage"));

			builder.Services.AddControllers();
			builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
			builder.Services.AddScoped<IInvoiceService, InvoiceService>();

			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

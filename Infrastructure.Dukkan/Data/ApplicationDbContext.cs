using Domain.Dukkan.Models.OrderModule;
using Domain.Dukkan.Models.PaymentModule;
using Domain.Dukkan.Models.ProductModule;
using Domain.Dukkan.Models.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Dukkan.Data
{
    public class ApplicationDbContext : DbContext
    {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

        DbSet<Category> categories { get; set; }
        DbSet<Product> products { get; set; }
        DbSet<Order> orders { get; set; }
        DbSet<OrderItems> orderItems { get; set; }
        DbSet<Payment> payments { get; set; }
        DbSet<Customer> customers { get; set; }


    }
}

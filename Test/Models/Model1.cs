using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Test.Models
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=SpaModel1") // Đảm bảo "Model1" là tên chuỗi kết nối (connection string) trong Web.config
        {
        }

        public virtual DbSet<Appointment_Combos> Appointment_Combos { get; set; }
        public virtual DbSet<Appointment_Services> Appointment_Services { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<Blog_Posts> Blog_Posts { get; set; }
        public virtual DbSet<Combo> Combos { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Feedback_Technicians> Feedback_Technicians { get; set; }
        public virtual DbSet<Feedback> Feedbacks { get; set; }
        public virtual DbSet<Invoice_Tip_Distribution> Invoice_Tip_Distribution { get; set; }
        public virtual DbSet<Invoice> Invoices { get; set; }
        public virtual DbSet<Membership_Tiers> Membership_Tiers { get; set; }
        public virtual DbSet<Payroll> Payrolls { get; set; }
        public virtual DbSet<Product_Usage> Product_Usage { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Promotion> Promotions { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<SpaSetting> SpaSettings { get; set; }
        public virtual DbSet<Technician_Skills> Technician_Skills { get; set; }
        public virtual DbSet<Technician_Unavailability> Technician_Unavailability { get; set; }
        public virtual DbSet<User_Attendance> User_Attendance { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // --- CÁC CẤU HÌNH ĐƯỢC GIỮ LẠI ---

            modelBuilder.Entity<Appointment>()
                .HasMany(e => e.Appointment_Combos)
                .WithRequired(e => e.Appointment)
                .HasForeignKey(e => e.appointment_id);

            modelBuilder.Entity<Appointment>()
                .HasMany(e => e.Appointment_Services)
                .WithRequired(e => e.Appointment)
                .HasForeignKey(e => e.appointment_id);

            modelBuilder.Entity<Appointment>()
                .HasMany(e => e.Feedbacks)
                .WithRequired(e => e.Appointment)
                .HasForeignKey(e => e.appointment_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Appointment>()
                .HasMany(e => e.Invoices)
                .WithRequired(e => e.Appointment)
                .HasForeignKey(e => e.appointment_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Blog_Posts>()
                .Property(e => e.slug)
                .IsUnicode(false);

            modelBuilder.Entity<Combo>()
                .HasMany(e => e.Appointment_Combos)
                .WithRequired(e => e.Combo)
                .HasForeignKey(e => e.combo_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Combo>()
                .HasMany(e => e.Promotions)
                .WithOptional(e => e.Combo)
                .HasForeignKey(e => e.applicable_combo_id);

            modelBuilder.Entity<Combo>()
                .HasMany(e => e.Services)
                .WithMany(e => e.Combos)
                .Map(m => m.ToTable("Combo_Services").MapLeftKey("combo_id").MapRightKey("service_id"));

            modelBuilder.Entity<Customer>()
                .Property(e => e.phone_number)
                .IsUnicode(false);

            modelBuilder.Entity<Customer>()
                .Property(e => e.email)
                .IsUnicode(false);

            modelBuilder.Entity<Customer>()
                .HasMany(e => e.Appointments)
                .WithRequired(e => e.Customer)
                .HasForeignKey(e => e.customer_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customer>()
                .HasMany(e => e.Feedbacks)
                .WithRequired(e => e.Customer)
                .HasForeignKey(e => e.customer_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Feedback>()
                .HasMany(e => e.Feedback_Technicians)
                .WithRequired(e => e.Feedback)
                .HasForeignKey(e => e.feedback_id);

            modelBuilder.Entity<Invoice>()
                .HasMany(e => e.Invoice_Tip_Distribution)
                .WithRequired(e => e.Invoice)
                .HasForeignKey(e => e.invoice_id);

            modelBuilder.Entity<Membership_Tiers>()
                .HasMany(e => e.Customers)
                .WithOptional(e => e.Membership_Tiers)
                .HasForeignKey(e => e.membership_tier_id);

            modelBuilder.Entity<Membership_Tiers>()
                .HasMany(e => e.Promotions)
                .WithOptional(e => e.Membership_Tiers)
                .HasForeignKey(e => e.membership_tier_id);

            modelBuilder.Entity<Payroll>()
                .Property(e => e.period)
                .IsUnicode(false);

            modelBuilder.Entity<Payroll>()
                .Property(e => e.total_hours_worked)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Product>()
                .HasMany(e => e.Product_Usage)
                .WithRequired(e => e.Product)
                .HasForeignKey(e => e.product_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Promotion>()
                .Property(e => e.voucher_code)
                .IsUnicode(false);

            modelBuilder.Entity<Promotion>()
                .HasMany(e => e.Invoices)
                .WithOptional(e => e.Promotion)
                .HasForeignKey(e => e.applied_promotion_id);

            modelBuilder.Entity<Service>()
                .HasMany(e => e.Appointment_Services)
                .WithRequired(e => e.Service)
                .HasForeignKey(e => e.service_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Service>()
                .HasMany(e => e.Product_Usage)
                .WithRequired(e => e.Service)
                .HasForeignKey(e => e.service_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Service>()
                .HasMany(e => e.Promotions)
                .WithOptional(e => e.Service)
                .HasForeignKey(e => e.applicable_service_id);

            modelBuilder.Entity<Service>()
                .HasMany(e => e.Technician_Skills)
                .WithRequired(e => e.Service)
                .HasForeignKey(e => e.service_id);

            modelBuilder.Entity<SpaSetting>()
                .Property(e => e.setting_key)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.username)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.password_hash)
                .IsUnicode(false);

            // --- TẤT CẢ CÁC CẤU HÌNH QUAN HỆ CỦA <User> ĐÃ BỊ XÓA ---
            // (Vì chúng đã được xử lý bằng Data Annotations trong các file model)
            // Ví dụ: 
            // modelBuilder.Entity<User>()
            //    .HasMany(e => e.Appointments) ...  <-- ĐÃ XÓA
            //
            // modelBuilder.Entity<User>()
            //    .HasMany(e => e.Appointments1) ...  <-- ĐÃ XÓA
            //
            // modelBuilder.Entity<User>()
            //    .HasMany(e => e.Payrolls3) ...  <-- ĐÃ XÓA
            // ... (v.v.) ...
        }
    }
}
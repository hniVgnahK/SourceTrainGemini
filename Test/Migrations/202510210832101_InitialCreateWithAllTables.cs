namespace Test.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreateWithAllTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Appointment_Combos",
                c => new
                    {
                        appointment_id = c.Int(nullable: false),
                        combo_id = c.Int(nullable: false),
                        price_at_booking = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => new { t.appointment_id, t.combo_id })
                .ForeignKey("dbo.Appointments", t => t.appointment_id, cascadeDelete: true)
                .ForeignKey("dbo.Combos", t => t.combo_id)
                .Index(t => t.appointment_id)
                .Index(t => t.combo_id);
            
            CreateTable(
                "dbo.Appointments",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        customer_id = c.Int(nullable: false),
                        start_time = c.DateTime(nullable: false),
                        end_time = c.DateTime(nullable: false),
                        status = c.String(nullable: false, maxLength: 50),
                        notes = c.String(),
                        actual_check_in_time = c.DateTime(),
                        actual_check_out_time = c.DateTime(),
                        deposit_required = c.Boolean(nullable: false),
                        deposit_amount = c.Decimal(precision: 18, scale: 2),
                        deposit_status = c.String(maxLength: 50),
                        refund_date = c.DateTime(),
                        refund_processed_by_user_id = c.Int(),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Customers", t => t.customer_id)
                .ForeignKey("dbo.Users", t => t.refund_processed_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.customer_id)
                .Index(t => t.refund_processed_by_user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Appointment_Services",
                c => new
                    {
                        appointment_id = c.Int(nullable: false),
                        service_id = c.Int(nullable: false),
                        technician_id = c.Int(nullable: false),
                        price_at_booking = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => new { t.appointment_id, t.service_id })
                .ForeignKey("dbo.Services", t => t.service_id)
                .ForeignKey("dbo.Users", t => t.technician_id, cascadeDelete: true)
                .ForeignKey("dbo.Appointments", t => t.appointment_id, cascadeDelete: true)
                .Index(t => t.appointment_id)
                .Index(t => t.service_id)
                .Index(t => t.technician_id);
            
            CreateTable(
                "dbo.Services",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        name = c.String(nullable: false, maxLength: 100),
                        description = c.String(),
                        duration_minutes = c.Int(nullable: false),
                        price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Combos",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        name = c.String(nullable: false, maxLength: 100),
                        description = c.String(),
                        price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        full_name = c.String(nullable: false, maxLength: 100),
                        role = c.String(nullable: false, maxLength: 50),
                        username = c.String(nullable: false, maxLength: 50, unicode: false),
                        password_hash = c.String(nullable: false, maxLength: 255, unicode: false),
                        hourly_rate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                        is_active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.User_Attendance",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        user_id = c.Int(nullable: false),
                        attendance_date = c.DateTime(nullable: false, storeType: "date"),
                        clock_in_time = c.Time(precision: 7),
                        clock_out_time = c.Time(precision: 7),
                        status = c.String(nullable: false, maxLength: 50),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.user_id, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Blog_Posts",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        title = c.String(nullable: false, maxLength: 255),
                        content = c.String(nullable: false),
                        slug = c.String(nullable: false, maxLength: 255, unicode: false),
                        author_id = c.Int(nullable: false),
                        status = c.String(nullable: false, maxLength: 50),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.author_id, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.author_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        full_name = c.String(nullable: false, maxLength: 100),
                        phone_number = c.String(nullable: false, maxLength: 20, unicode: false),
                        email = c.String(maxLength: 100, unicode: false),
                        notes = c.String(),
                        membership_tier_id = c.Int(),
                        total_spend = c.Decimal(nullable: false, precision: 18, scale: 2),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Membership_Tiers", t => t.membership_tier_id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.membership_tier_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Feedbacks",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        appointment_id = c.Int(nullable: false),
                        customer_id = c.Int(nullable: false),
                        rating_spa = c.Int(),
                        comment_spa = c.String(),
                        created_at = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Customers", t => t.customer_id)
                .ForeignKey("dbo.Appointments", t => t.appointment_id)
                .Index(t => t.appointment_id)
                .Index(t => t.customer_id);
            
            CreateTable(
                "dbo.Feedback_Technicians",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        feedback_id = c.Int(nullable: false),
                        technician_id = c.Int(nullable: false),
                        rating_staff = c.Int(),
                        comment_staff = c.String(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Feedbacks", t => t.feedback_id, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.technician_id, cascadeDelete: true)
                .Index(t => t.feedback_id)
                .Index(t => t.technician_id);
            
            CreateTable(
                "dbo.Membership_Tiers",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        name = c.String(nullable: false, maxLength: 50),
                        min_spend_required = c.Decimal(nullable: false, precision: 18, scale: 2),
                        description = c.String(),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Promotions",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        name = c.String(nullable: false, maxLength: 100),
                        description = c.String(),
                        promotion_type = c.String(nullable: false, maxLength: 50),
                        discount_type = c.String(nullable: false, maxLength: 50),
                        discount_value = c.Decimal(nullable: false, precision: 18, scale: 2),
                        voucher_code = c.String(maxLength: 50, unicode: false),
                        membership_tier_id = c.Int(),
                        applicable_service_id = c.Int(),
                        applicable_combo_id = c.Int(),
                        start_date = c.DateTime(nullable: false),
                        end_date = c.DateTime(nullable: false),
                        is_active = c.Boolean(nullable: false),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Membership_Tiers", t => t.membership_tier_id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .ForeignKey("dbo.Combos", t => t.applicable_combo_id)
                .ForeignKey("dbo.Services", t => t.applicable_service_id)
                .Index(t => t.membership_tier_id)
                .Index(t => t.applicable_service_id)
                .Index(t => t.applicable_combo_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Invoices",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        appointment_id = c.Int(nullable: false),
                        subtotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        discount_amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        applied_promotion_id = c.Int(),
                        deposit_applied_amount = c.Decimal(precision: 18, scale: 2),
                        total_amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        tip_amount = c.Decimal(precision: 18, scale: 2),
                        payment_method = c.String(maxLength: 50),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                        status = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Promotions", t => t.applied_promotion_id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .ForeignKey("dbo.Appointments", t => t.appointment_id)
                .Index(t => t.appointment_id)
                .Index(t => t.applied_promotion_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Invoice_Tip_Distribution",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        invoice_id = c.Int(nullable: false),
                        technician_id = c.Int(nullable: false),
                        amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Invoices", t => t.invoice_id, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.technician_id, cascadeDelete: true)
                .Index(t => t.invoice_id)
                .Index(t => t.technician_id);
            
            CreateTable(
                "dbo.Payroll",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        user_id = c.Int(nullable: false),
                        period = c.String(nullable: false, maxLength: 7, unicode: false),
                        total_hours_worked = c.Decimal(nullable: false, precision: 10, scale: 2),
                        hourly_rate_snapshot = c.Decimal(nullable: false, precision: 18, scale: 2),
                        tips_total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        final_salary = c.Decimal(nullable: false, precision: 18, scale: 2),
                        status = c.String(nullable: false, maxLength: 50),
                        created_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_at = c.DateTime(nullable: false),
                        updated_by_user_id = c.Int(),
                        payment_date = c.DateTime(),
                        payment_processed_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.user_id, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.payment_processed_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id)
                .Index(t => t.payment_processed_by_user_id);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        name = c.String(nullable: false, maxLength: 100),
                        unit = c.String(maxLength: 50),
                        quantity_in_stock = c.Int(nullable: false),
                        minimum_level = c.Int(),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Product_Usage",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        product_id = c.Int(nullable: false),
                        service_id = c.Int(nullable: false),
                        quantity_used = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Products", t => t.product_id)
                .ForeignKey("dbo.Services", t => t.service_id)
                .Index(t => t.product_id)
                .Index(t => t.service_id);
            
            CreateTable(
                "dbo.Technician_Unavailability",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        technician_id = c.Int(nullable: false),
                        start_time = c.DateTime(nullable: false),
                        end_time = c.DateTime(nullable: false),
                        reason = c.String(maxLength: 255),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        created_by_user_id = c.Int(),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Users", t => t.created_by_user_id)
                .ForeignKey("dbo.Users", t => t.technician_id, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.technician_id)
                .Index(t => t.created_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Technician_Skills",
                c => new
                    {
                        technician_id = c.Int(nullable: false),
                        service_id = c.Int(nullable: false),
                        duration_minutes = c.Int(),
                    })
                .PrimaryKey(t => new { t.technician_id, t.service_id })
                .ForeignKey("dbo.Users", t => t.technician_id, cascadeDelete: true)
                .ForeignKey("dbo.Services", t => t.service_id, cascadeDelete: true)
                .Index(t => t.technician_id)
                .Index(t => t.service_id);
            
            CreateTable(
                "dbo.SpaSettings",
                c => new
                    {
                        setting_key = c.String(nullable: false, maxLength: 100, unicode: false),
                        display_name = c.String(nullable: false, maxLength: 255),
                        setting_value = c.String(nullable: false, maxLength: 255),
                        description = c.String(),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(nullable: false),
                        updated_by_user_id = c.Int(),
                    })
                .PrimaryKey(t => t.setting_key)
                .ForeignKey("dbo.Users", t => t.updated_by_user_id)
                .Index(t => t.updated_by_user_id);
            
            CreateTable(
                "dbo.Combo_Services",
                c => new
                    {
                        combo_id = c.Int(nullable: false),
                        service_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.combo_id, t.service_id })
                .ForeignKey("dbo.Combos", t => t.combo_id, cascadeDelete: true)
                .ForeignKey("dbo.Services", t => t.service_id, cascadeDelete: true)
                .Index(t => t.combo_id)
                .Index(t => t.service_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Invoices", "appointment_id", "dbo.Appointments");
            DropForeignKey("dbo.Feedbacks", "appointment_id", "dbo.Appointments");
            DropForeignKey("dbo.Appointment_Services", "appointment_id", "dbo.Appointments");
            DropForeignKey("dbo.Technician_Skills", "service_id", "dbo.Services");
            DropForeignKey("dbo.Promotions", "applicable_service_id", "dbo.Services");
            DropForeignKey("dbo.Product_Usage", "service_id", "dbo.Services");
            DropForeignKey("dbo.Combo_Services", "service_id", "dbo.Services");
            DropForeignKey("dbo.Combo_Services", "combo_id", "dbo.Combos");
            DropForeignKey("dbo.Promotions", "applicable_combo_id", "dbo.Combos");
            DropForeignKey("dbo.Users", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Technician_Unavailability", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.SpaSettings", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Services", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Promotions", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Products", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Payroll", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Membership_Tiers", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Invoices", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Customers", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Combos", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Blog_Posts", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.User_Attendance", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Appointments", "updated_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Technician_Unavailability", "technician_id", "dbo.Users");
            DropForeignKey("dbo.Invoice_Tip_Distribution", "technician_id", "dbo.Users");
            DropForeignKey("dbo.Technician_Skills", "technician_id", "dbo.Users");
            DropForeignKey("dbo.Appointment_Services", "technician_id", "dbo.Users");
            DropForeignKey("dbo.Appointments", "refund_processed_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Payroll", "payment_processed_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Payroll", "user_id", "dbo.Users");
            DropForeignKey("dbo.Feedback_Technicians", "technician_id", "dbo.Users");
            DropForeignKey("dbo.Users", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Technician_Unavailability", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Services", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Promotions", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Products", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Product_Usage", "product_id", "dbo.Products");
            DropForeignKey("dbo.Payroll", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Membership_Tiers", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Invoices", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Customers", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Promotions", "membership_tier_id", "dbo.Membership_Tiers");
            DropForeignKey("dbo.Invoices", "applied_promotion_id", "dbo.Promotions");
            DropForeignKey("dbo.Invoice_Tip_Distribution", "invoice_id", "dbo.Invoices");
            DropForeignKey("dbo.Customers", "membership_tier_id", "dbo.Membership_Tiers");
            DropForeignKey("dbo.Feedbacks", "customer_id", "dbo.Customers");
            DropForeignKey("dbo.Feedback_Technicians", "feedback_id", "dbo.Feedbacks");
            DropForeignKey("dbo.Appointments", "customer_id", "dbo.Customers");
            DropForeignKey("dbo.Combos", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.User_Attendance", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Appointments", "created_by_user_id", "dbo.Users");
            DropForeignKey("dbo.Blog_Posts", "author_id", "dbo.Users");
            DropForeignKey("dbo.User_Attendance", "user_id", "dbo.Users");
            DropForeignKey("dbo.Appointment_Combos", "combo_id", "dbo.Combos");
            DropForeignKey("dbo.Appointment_Services", "service_id", "dbo.Services");
            DropForeignKey("dbo.Appointment_Combos", "appointment_id", "dbo.Appointments");
            DropIndex("dbo.Combo_Services", new[] { "service_id" });
            DropIndex("dbo.Combo_Services", new[] { "combo_id" });
            DropIndex("dbo.SpaSettings", new[] { "updated_by_user_id" });
            DropIndex("dbo.Technician_Skills", new[] { "service_id" });
            DropIndex("dbo.Technician_Skills", new[] { "technician_id" });
            DropIndex("dbo.Technician_Unavailability", new[] { "updated_by_user_id" });
            DropIndex("dbo.Technician_Unavailability", new[] { "created_by_user_id" });
            DropIndex("dbo.Technician_Unavailability", new[] { "technician_id" });
            DropIndex("dbo.Product_Usage", new[] { "service_id" });
            DropIndex("dbo.Product_Usage", new[] { "product_id" });
            DropIndex("dbo.Products", new[] { "updated_by_user_id" });
            DropIndex("dbo.Products", new[] { "created_by_user_id" });
            DropIndex("dbo.Payroll", new[] { "payment_processed_by_user_id" });
            DropIndex("dbo.Payroll", new[] { "updated_by_user_id" });
            DropIndex("dbo.Payroll", new[] { "created_by_user_id" });
            DropIndex("dbo.Payroll", new[] { "user_id" });
            DropIndex("dbo.Invoice_Tip_Distribution", new[] { "technician_id" });
            DropIndex("dbo.Invoice_Tip_Distribution", new[] { "invoice_id" });
            DropIndex("dbo.Invoices", new[] { "updated_by_user_id" });
            DropIndex("dbo.Invoices", new[] { "created_by_user_id" });
            DropIndex("dbo.Invoices", new[] { "applied_promotion_id" });
            DropIndex("dbo.Invoices", new[] { "appointment_id" });
            DropIndex("dbo.Promotions", new[] { "updated_by_user_id" });
            DropIndex("dbo.Promotions", new[] { "created_by_user_id" });
            DropIndex("dbo.Promotions", new[] { "applicable_combo_id" });
            DropIndex("dbo.Promotions", new[] { "applicable_service_id" });
            DropIndex("dbo.Promotions", new[] { "membership_tier_id" });
            DropIndex("dbo.Membership_Tiers", new[] { "updated_by_user_id" });
            DropIndex("dbo.Membership_Tiers", new[] { "created_by_user_id" });
            DropIndex("dbo.Feedback_Technicians", new[] { "technician_id" });
            DropIndex("dbo.Feedback_Technicians", new[] { "feedback_id" });
            DropIndex("dbo.Feedbacks", new[] { "customer_id" });
            DropIndex("dbo.Feedbacks", new[] { "appointment_id" });
            DropIndex("dbo.Customers", new[] { "updated_by_user_id" });
            DropIndex("dbo.Customers", new[] { "created_by_user_id" });
            DropIndex("dbo.Customers", new[] { "membership_tier_id" });
            DropIndex("dbo.Blog_Posts", new[] { "updated_by_user_id" });
            DropIndex("dbo.Blog_Posts", new[] { "author_id" });
            DropIndex("dbo.User_Attendance", new[] { "updated_by_user_id" });
            DropIndex("dbo.User_Attendance", new[] { "created_by_user_id" });
            DropIndex("dbo.User_Attendance", new[] { "user_id" });
            DropIndex("dbo.Users", new[] { "updated_by_user_id" });
            DropIndex("dbo.Users", new[] { "created_by_user_id" });
            DropIndex("dbo.Combos", new[] { "updated_by_user_id" });
            DropIndex("dbo.Combos", new[] { "created_by_user_id" });
            DropIndex("dbo.Services", new[] { "updated_by_user_id" });
            DropIndex("dbo.Services", new[] { "created_by_user_id" });
            DropIndex("dbo.Appointment_Services", new[] { "technician_id" });
            DropIndex("dbo.Appointment_Services", new[] { "service_id" });
            DropIndex("dbo.Appointment_Services", new[] { "appointment_id" });
            DropIndex("dbo.Appointments", new[] { "updated_by_user_id" });
            DropIndex("dbo.Appointments", new[] { "created_by_user_id" });
            DropIndex("dbo.Appointments", new[] { "refund_processed_by_user_id" });
            DropIndex("dbo.Appointments", new[] { "customer_id" });
            DropIndex("dbo.Appointment_Combos", new[] { "combo_id" });
            DropIndex("dbo.Appointment_Combos", new[] { "appointment_id" });
            DropTable("dbo.Combo_Services");
            DropTable("dbo.SpaSettings");
            DropTable("dbo.Technician_Skills");
            DropTable("dbo.Technician_Unavailability");
            DropTable("dbo.Product_Usage");
            DropTable("dbo.Products");
            DropTable("dbo.Payroll");
            DropTable("dbo.Invoice_Tip_Distribution");
            DropTable("dbo.Invoices");
            DropTable("dbo.Promotions");
            DropTable("dbo.Membership_Tiers");
            DropTable("dbo.Feedback_Technicians");
            DropTable("dbo.Feedbacks");
            DropTable("dbo.Customers");
            DropTable("dbo.Blog_Posts");
            DropTable("dbo.User_Attendance");
            DropTable("dbo.Users");
            DropTable("dbo.Combos");
            DropTable("dbo.Services");
            DropTable("dbo.Appointment_Services");
            DropTable("dbo.Appointments");
            DropTable("dbo.Appointment_Combos");
        }
    }
}

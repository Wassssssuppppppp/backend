using Microsoft.EntityFrameworkCore;
using MKK.Models;

namespace MKK.Data
{
    public partial class LoanDbContext : DbContext
    {
        public LoanDbContext() { }

        public LoanDbContext(DbContextOptions<LoanDbContext> options) : base(options) { }

        public virtual DbSet<Administrator> Administrators { get; set; }
        public virtual DbSet<AdministratorPosition> AdministratorPositions { get; set; }
        public virtual DbSet<AppraiserPosition> AppraiserPositions { get; set; }
        public virtual DbSet<Appraiser> Appraisers { get; set; }
        public virtual DbSet<ApprovedLoan> ApprovedLoans { get; set; }
        public virtual DbSet<ApprovedLoanStatus> ApprovedLoanStatuses { get; set; }
        public virtual DbSet<Assistant> Assistants { get; set; }
        public virtual DbSet<Bki> Bkis { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<BkiStatus> BkiStatuses { get; set; }
        public virtual DbSet<Borrower> Borrowers { get; set; }
        public virtual DbSet<CarRegistry> CarRegistries { get; set; }
        public virtual DbSet<CarStatus> CarStatuses { get; set; }
        public virtual DbSet<LoanApplication> LoanApplications { get; set; }
        public virtual DbSet<LoanApplicationStatus> LoanApplicationStatuses { get; set; }
        public virtual DbSet<LoanTerms> LoanTerms { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<Rejection> Rejections { get; set; }
        public virtual DbSet<AdminCredentials> AdminCredentials { get; set; }
        public virtual DbSet<RejectionStatus> RejectionStatuses { get; set; } 
        public virtual DbSet<Position> Positions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=postgres;Username=postgres;Password=1234;Search Path=mikro");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("mikro");

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users", "mikro");
                entity.HasKey(e => e.UserId);

                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Login).HasColumnName("login");
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
                entity.Property(e => e.Role).HasColumnName("role");
                entity.Property(e => e.ProfileId).HasColumnName("profile_id");
            });
            modelBuilder.Entity<RejectionStatus>(entity =>
            {
                entity.ToTable("rejections_status", "mikro");
                entity.HasKey(e => e.RejectionStatusId);

                entity.Property(e => e.RejectionStatusId).HasColumnName("rejection_status_id");
                entity.Property(e => e.StatusName).HasColumnName("status_name");
            });
            modelBuilder.Entity<Rejection>(entity =>
            {
                entity.ToTable("rejections", "mikro");
                entity.HasKey(e => e.LoanId);

                entity.Property(e => e.LoanId).HasColumnName("loan_id");
                entity.Property(e => e.RejectionStatusId).HasColumnName("rejection_status_id");
                entity.Property(e => e.RejectionDate).HasColumnName("rejection_date");

                entity.HasOne(d => d.RejectionStatus)
                    .WithMany()
                    .HasForeignKey(d => d.RejectionStatusId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
            modelBuilder.Entity<Position>(entity =>
            {
                entity.ToTable("positions", "mikro");
                entity.HasKey(e => e.PositionId);
                entity.Property(e => e.PositionId).HasColumnName("position_id");
                entity.Property(e => e.PositionName).HasColumnName("position_name");
            });
            modelBuilder.Entity<Assistant>(entity =>
            {
                entity.ToTable("assistants", "mikro");
                entity.HasKey(e => e.AssistantId);
                entity.Property(e => e.AssistantId).HasColumnName("assistant_id");
                entity.Property(e => e.Fio).HasColumnName("fio");
                entity.Property(e => e.Phone).HasColumnName("phone");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.PositionId).HasColumnName("position_id");

                entity.HasOne(d => d.Position)
                      .WithMany()
                      .HasForeignKey(d => d.PositionId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<AdministratorPosition>(entity =>
            {
                entity.ToTable("administrator_positions");
                entity.HasKey(e => e.PositionId);
                entity.Property(e => e.PositionName).HasColumnName("position_name");
            });
            modelBuilder.Entity<Administrator>(entity =>
            {
                entity.ToTable("administrators");
                entity.HasKey(e => e.AdministratorId);
                entity.Property(e => e.Fio).HasColumnName("fio");
                entity.Property(e => e.Phone).HasColumnName("phone");
                entity.Property(e => e.PositionId).HasColumnName("position_id");

                entity.HasOne(d => d.Position)
                      .WithMany()
                      .HasForeignKey(d => d.PositionId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            modelBuilder.Entity<AppraiserPosition>(entity =>
            {
                entity.ToTable("appraiser_positions", "mikro");
                entity.HasKey(e => e.PositionId);
                entity.Property(e => e.PositionId).HasColumnName("position_id");
                entity.Property(e => e.PositionName).HasColumnName("position_name");
            });
            modelBuilder.Entity<Appraiser>(entity =>
            {
                entity.ToTable("appraisers", "mikro");
                entity.HasKey(e => e.AppraiserId);
                entity.Property(e => e.AppraiserId).HasColumnName("appraiser_id");
                entity.Property(e => e.Fio).HasColumnName("fio");
                entity.Property(e => e.Phone).HasColumnName("phone");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.PositionId).HasColumnName("position_id");

                entity.HasOne(d => d.Position)
                    .WithMany()
                    .HasForeignKey(d => d.PositionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Bki>().HasKey(e => e.BkiId);
            modelBuilder.Entity<BkiStatus>().HasKey(e => e.BkiStatusId);
            modelBuilder.Entity<Borrower>().HasKey(e => e.BorrowerId);
            modelBuilder.Entity<CarRegistry>().HasKey(e => e.CarId);
            modelBuilder.Entity<CarStatus>().HasKey(e => e.CarStatusId);
            modelBuilder.Entity<LoanApplication>().HasKey(e => e.LoanId);
            modelBuilder.Entity<LoanApplicationStatus>().HasKey(e => e.LoanApplicationStatusId);
            modelBuilder.Entity<LoanTerms>().HasKey(e => e.LoanTermsId);
            modelBuilder.Entity<Payment>().HasKey(e => e.PaymentId);
            modelBuilder.Entity<AdminCredentials>().HasKey(e => e.AdministratorId);

            modelBuilder.Entity<ApprovedLoan>()
                .ToTable("approved_loans", "mikro");

            modelBuilder.Entity<ApprovedLoanStatus>().HasKey(e => e.ApprovedLoanStatusId);

            modelBuilder.HasSequence("gen_admin", "mikro");
            modelBuilder.HasSequence("gen_appraiser", "mikro");
            modelBuilder.HasSequence("gen_approved_loan_status", "mikro");
            modelBuilder.HasSequence("gen_assistant", "mikro");
            modelBuilder.HasSequence("gen_bki", "mikro");
            modelBuilder.HasSequence("gen_bki_status", "mikro");
            modelBuilder.HasSequence("gen_borrower", "mikro");
            modelBuilder.HasSequence("gen_car", "mikro");
            modelBuilder.HasSequence("gen_loan", "mikro");
            modelBuilder.HasSequence("gen_loan_application_status", "mikro");
            modelBuilder.HasSequence("gen_payment", "mikro");
            modelBuilder.HasSequence("gen_term", "mikro");

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

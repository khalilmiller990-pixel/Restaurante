using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Restaurante.Datos;

#nullable disable

namespace Restaurante.Migrations
{
    [DbContext(typeof(RestauranteDbContext))]
    [Migration("20261128000000_RolesUsuarios")]
    public partial class RolesUsuarios : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    ContrasenaHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NombreUsuario",
                table: "Usuarios",
                column: "NombreUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolId",
                table: "Usuarios",
                column: "RolId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Usuarios");
            migrationBuilder.DropTable(name: "Roles");
        }

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);
            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Restaurante.Datos.Entidades.Categorias", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("detalle").IsRequired().HasColumnType("nvarchar(max)");
                b.HasKey("Id");
                b.ToTable("Categorias");
            });

            modelBuilder.Entity("Restaurante.Datos.Entidades.Producto", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<int>("CategoriasId").HasColumnType("int");
                b.Property<decimal>("Costo_Fabricacion").HasColumnType("decimal(18,2)");
                b.Property<string>("Nombre").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                b.Property<decimal>("PVP").HasColumnType("decimal(18,2)");
                b.HasKey("Id");
                b.HasIndex("CategoriasId");
                b.ToTable("Productos");
            });

            modelBuilder.Entity("Restaurante.Datos.Entidades.Rol", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("Nombre").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
                b.HasKey("Id");
                b.ToTable("Roles");
            });

            modelBuilder.Entity("Restaurante.Datos.Entidades.Usuario", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("ContrasenaHash").IsRequired().HasMaxLength(256).HasColumnType("nvarchar(256)");
                b.Property<string>("Correo").IsRequired().HasMaxLength(254).HasColumnType("nvarchar(254)");
                b.Property<string>("NombreCompleto").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
                b.Property<string>("NombreUsuario").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
                b.Property<int>("RolId").HasColumnType("int");
                b.HasKey("Id");
                b.HasIndex("NombreUsuario").IsUnique();
                b.HasIndex("RolId");
                b.ToTable("Usuarios");
            });

            modelBuilder.Entity("Restaurante.Datos.Entidades.Producto", b =>
            {
                b.HasOne("Restaurante.Datos.Entidades.Categorias", "Categorias")
                    .WithMany().HasForeignKey("CategoriasId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                b.Navigation("Categorias");
            });

            modelBuilder.Entity("Restaurante.Datos.Entidades.Usuario", b =>
            {
                b.HasOne("Restaurante.Datos.Entidades.Rol", "Rol")
                    .WithMany("Usuarios").HasForeignKey("RolId").OnDelete(DeleteBehavior.Restrict).IsRequired();
                b.Navigation("Rol");
            });

            modelBuilder.Entity("Restaurante.Datos.Entidades.Rol", b => b.Navigation("Usuarios"));
        }
    }
}

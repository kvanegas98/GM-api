using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class InitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           /* migrationBuilder.CreateTable(
                name: "categoria",
                columns: table => new
                {
                    idcategoria = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    nombre = table.Column<string>(maxLength: 50, nullable: false),
                    descripcion = table.Column<string>(maxLength: 256, nullable: true),
                    condicion = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria", x => x.idcategoria);
                });

            migrationBuilder.CreateTable(
                name: "categoriag",
                columns: table => new
                {
                    idcategoriagastos = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    nombre = table.Column<string>(maxLength: 50, nullable: false),
                    descripcion = table.Column<string>(maxLength: 256, nullable: true),
                    condicion = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoriag", x => x.idcategoriagastos);
                });

            migrationBuilder.CreateTable(
                name: "persona",
                columns: table => new
                {
                    idpersona = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    tipo_persona = table.Column<string>(nullable: false),
                    nombre = table.Column<string>(maxLength: 100, nullable: false),
                    tipo_documento = table.Column<string>(nullable: true),
                    num_documento = table.Column<string>(nullable: true),
                    direccion = table.Column<string>(nullable: true),
                    telefono = table.Column<string>(nullable: true),
                    email = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona", x => x.idpersona);
                });

            migrationBuilder.CreateTable(
                name: "rol",
                columns: table => new
                {
                    idrol = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    nombre = table.Column<string>(maxLength: 30, nullable: false),
                    descripcion = table.Column<string>(maxLength: 256, nullable: true),
                    condicion = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rol", x => x.idrol);
                });

            migrationBuilder.CreateTable(
                name: "articulo",
                columns: table => new
                {
                    idarticulo = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    idcategoria = table.Column<int>(nullable: false),
                    codigo = table.Column<string>(nullable: true),
                    nombre = table.Column<string>(maxLength: 50, nullable: true),
                    precio_venta = table.Column<decimal>(nullable: false),
                    stock = table.Column<int>(nullable: false),
                    descripcion = table.Column<string>(nullable: true),
                    condicion = table.Column<bool>(nullable: false),
                    precio_compra = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_articulo", x => x.idarticulo);
                    table.ForeignKey(
                        name: "FK_articulo_categoria_idcategoria",
                        column: x => x.idcategoria,
                        principalTable: "categoria",
                        principalColumn: "idcategoria",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gastos",
                columns: table => new
                {
                    idgastos = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    idcategoriagastos = table.Column<int>(nullable: false),
                    nombre = table.Column<string>(maxLength: 50, nullable: false),
                    fecha_hora = table.Column<DateTime>(nullable: false),
                    valor = table.Column<decimal>(nullable: false),
                    descripcion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gastos", x => x.idgastos);
                    table.ForeignKey(
                        name: "FK_gastos_categoriag_idcategoriagastos",
                        column: x => x.idcategoriagastos,
                        principalTable: "categoriag",
                        principalColumn: "idcategoriagastos",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    idusuario = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    idrol = table.Column<int>(nullable: false),
                    nombre = table.Column<string>(maxLength: 100, nullable: false),
                    tipo_documento = table.Column<string>(nullable: true),
                    num_documento = table.Column<string>(nullable: true),
                    direccion = table.Column<string>(nullable: true),
                    telefono = table.Column<string>(nullable: true),
                    email = table.Column<string>(nullable: false),
                    password_hash = table.Column<byte[]>(nullable: false),
                    password_salt = table.Column<byte[]>(nullable: false),
                    condicion = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario", x => x.idusuario);
                    table.ForeignKey(
                        name: "FK_usuario_rol_idrol",
                        column: x => x.idrol,
                        principalTable: "rol",
                        principalColumn: "idrol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ingreso",
                columns: table => new
                {
                    idingreso = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    idproveedor = table.Column<int>(nullable: false),
                    idusuario = table.Column<int>(nullable: false),
                    tipo_comprobante = table.Column<string>(nullable: false),
                    serie_comprobante = table.Column<string>(nullable: true),
                    num_comprobante = table.Column<string>(nullable: false),
                    fecha_hora = table.Column<DateTime>(nullable: false),
                    impuesto = table.Column<decimal>(nullable: false),
                    total = table.Column<decimal>(nullable: false),
                    estado = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ingreso", x => x.idingreso);
                    table.ForeignKey(
                        name: "FK_ingreso_persona_idproveedor",
                        column: x => x.idproveedor,
                        principalTable: "persona",
                        principalColumn: "idpersona",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ingreso_usuario_idusuario",
                        column: x => x.idusuario,
                        principalTable: "usuario",
                        principalColumn: "idusuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "venta",
                columns: table => new
                {
                    idventa = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    idcliente = table.Column<int>(nullable: false),
                    idusuario = table.Column<int>(nullable: false),
                    tipo_comprobante = table.Column<string>(nullable: false),
                    fecha_hora = table.Column<DateTime>(nullable: false),
                    impuesto = table.Column<decimal>(nullable: false),
                    total = table.Column<decimal>(nullable: false),
                    estado = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_venta", x => x.idventa);
                    table.ForeignKey(
                        name: "FK_venta_persona_idcliente",
                        column: x => x.idcliente,
                        principalTable: "persona",
                        principalColumn: "idpersona",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_venta_usuario_idusuario",
                        column: x => x.idusuario,
                        principalTable: "usuario",
                        principalColumn: "idusuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_ingreso",
                columns: table => new
                {
                    iddetalle_ingreso = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    idingreso = table.Column<int>(nullable: false),
                    idarticulo = table.Column<int>(nullable: false),
                    cantidad = table.Column<int>(nullable: false),
                    precio = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_ingreso", x => x.iddetalle_ingreso);
                    table.ForeignKey(
                        name: "FK_detalle_ingreso_articulo_idarticulo",
                        column: x => x.idarticulo,
                        principalTable: "articulo",
                        principalColumn: "idarticulo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detalle_ingreso_ingreso_idingreso",
                        column: x => x.idingreso,
                        principalTable: "ingreso",
                        principalColumn: "idingreso",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_venta",
                columns: table => new
                {
                    iddetalle_venta = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    idventa = table.Column<int>(nullable: false),
                    idarticulo = table.Column<int>(nullable: false),
                    cantidad = table.Column<int>(nullable: false),
                    precio = table.Column<decimal>(nullable: false),
                    descuento = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_venta", x => x.iddetalle_venta);
                    table.ForeignKey(
                        name: "FK_detalle_venta_articulo_idarticulo",
                        column: x => x.idarticulo,
                        principalTable: "articulo",
                        principalColumn: "idarticulo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detalle_venta_venta_idventa",
                        column: x => x.idventa,
                        principalTable: "venta",
                        principalColumn: "idventa",
                        onDelete: ReferentialAction.Cascade);
                });*/

            migrationBuilder.CreateIndex(
                name: "IX_articulo_idcategoria",
                table: "articulo",
                column: "idcategoria");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_ingreso_idarticulo",
                table: "detalle_ingreso",
                column: "idarticulo");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_ingreso_idingreso",
                table: "detalle_ingreso",
                column: "idingreso");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_venta_idarticulo",
                table: "detalle_venta",
                column: "idarticulo");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_venta_idventa",
                table: "detalle_venta",
                column: "idventa");

            migrationBuilder.CreateIndex(
                name: "IX_gastos_idcategoriagastos",
                table: "gastos",
                column: "idcategoriagastos");

            migrationBuilder.CreateIndex(
                name: "IX_ingreso_idproveedor",
                table: "ingreso",
                column: "idproveedor");

            migrationBuilder.CreateIndex(
                name: "IX_ingreso_idusuario",
                table: "ingreso",
                column: "idusuario");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_idrol",
                table: "usuario",
                column: "idrol");

            migrationBuilder.CreateIndex(
                name: "IX_venta_idcliente",
                table: "venta",
                column: "idcliente");

            migrationBuilder.CreateIndex(
                name: "IX_venta_idusuario",
                table: "venta",
                column: "idusuario");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "detalle_ingreso");

            migrationBuilder.DropTable(
                name: "detalle_venta");

            migrationBuilder.DropTable(
                name: "gastos");

            migrationBuilder.DropTable(
                name: "ingreso");

            migrationBuilder.DropTable(
                name: "articulo");

            migrationBuilder.DropTable(
                name: "venta");

            migrationBuilder.DropTable(
                name: "categoriag");

            migrationBuilder.DropTable(
                name: "categoria");

            migrationBuilder.DropTable(
                name: "persona");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "rol");
        }
    }
}

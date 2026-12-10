using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var categories = new List<Category>
{
    new(1, "Empaques y Embalaje"),
    new(2, "Insumos de Oficina"),
    new(3, "Materia Prima")
};

var suppliers = new List<Supplier>
{
    new(1, "Distribuidora Caribe S.R.L.", "ventas@distcaribe.do", "809-555-0101"),
    new(2, "Suplidora Nacional", "contacto@suplinacional.do", "809-555-0202")
};

var products = new ConcurrentBag<Product>
{
    new(1, "PRD-001", "Cajas Cartón Mediana", 1, 45, 15, true),
    new(2, "PRD-002", "Cinta Adhesiva Industrial", 1, 8, 12, true),
    new(3, "PRD-003", "Resma Papel Bond 8.5x11", 2, 30, 10, true)
};

var movements = new List<Movement>
{
    new(1, "PRD-001", "Cajas Cartón Mediana", "ENTRADA", 45, "Stock inicial", DateTime.Now.AddDays(-2)),
    new(2, "PRD-002", "Cinta Adhesiva Industrial", "ENTRADA", 8, "Stock inicial", DateTime.Now.AddDays(-1))
};

int nextProdId = 4;
int nextMovId = 3;

string Layout(string title, string body, bool auth = true) => $@"<!DOCTYPE html>
<html lang='es'>
<head>
  <meta charset='utf-8' />
  <meta name='viewport' content='width=device-width, initial-scale=1' />
  <title>{title} - BON Stock</title>
  <style>
    body {{ font-family: 'Segoe UI', Arial, sans-serif; margin: 0; background: #f4f6f9; color: #1f2937; }}
    nav {{ background: #0f172a; color: #fff; padding: 14px 28px; display: flex; justify-content: space-between; align-items: center; }}
    nav a {{ color: #e2e8f0; text-decoration: none; margin-right: 18px; font-weight: 500; }}
    nav a:hover {{ color: #38bdf8; }}
    .container {{ max-width: 1050px; margin: 28px auto; background: #fff; padding: 26px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,.06); }}
    h1, h2 {{ margin-top: 0; color: #0f172a; }}
    table {{ width: 100%; border-collapse: collapse; margin-top: 16px; }}
    th, td {{ padding: 11px 12px; border-bottom: 1px solid #e5e7eb; text-align: left; }}
    th {{ background: #f8fafc; font-weight: 600; }}
    .btn {{ display: inline-block; padding: 9px 16px; background: #2563eb; color: #fff; border: none; border-radius: 6px; cursor: pointer; text-decoration: none; font-size: 14px; }}
    .btn-danger {{ background: #dc2626; }}
    .btn-secondary {{ background: #475569; }}
    .form-group {{ margin-bottom: 15px; }}
    label {{ display: block; font-weight: 600; margin-bottom: 5px; }}
    input, select {{ width: 100%; max-width: 420px; padding: 9px; border: 1px solid #cbd5e1; border-radius: 6px; }}
    .alert-danger {{ background: #fee2e2; color: #991b1b; padding: 12px; border-radius: 6px; margin-bottom: 16px; border: 1px solid #fca5a5; }}
    .alert-success {{ background: #dcfce7; color: #166534; padding: 12px; border-radius: 6px; margin-bottom: 16px; border: 1px solid #86efac; }}
    .badge-low {{ background: #fee2e2; color: #b91c1c; padding: 4px 8px; border-radius: 99px; font-size: 12px; font-weight: 700; }}
    .badge-ok {{ background: #dcfce7; color: #15803d; padding: 4px 8px; border-radius: 99px; font-size: 12px; font-weight: 700; }}
    .cards {{ display: grid; grid-template-columns: repeat(3, 1fr); gap: 16px; margin-bottom: 22px; }}
    .card {{ background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px; }}
  </style>
</head>
<body>
  {(auth ? @"<nav>
    <div><strong>BON Stock v1.0</strong></div>
    <div>
      <a href='/dashboard'>Dashboard</a>
      <a href='/products'>Productos</a>
      <a href='/movements/entry'>Entrada Stock</a>
      <a href='/movements/exit'>Salida Stock</a>
      <a href='/suppliers'>Proveedores</a>
      <a href='/login'>Salir</a>
    </div>
  </nav>" : "")}
  <div class='container'>{body}</div>
</body>
</html>";

app.MapGet("/", () => Results.Redirect("/login"));

app.MapGet("/login", (HttpRequest req) =>
{
    var err = req.Query.ContainsKey("error")
        ? "<div class='alert-danger' data-testid='login-error'>Credenciales inválidas. Verifica tu correo y contraseña.</div>"
        : "";
    var html = Layout("Iniciar Sesión", $@"
        <h1>BON Stock — Acceso al Sistema</h1>
        <p>Ingresa con tus credenciales autorizadas (Demo: <code>admin@bonstock.do</code> / <code>Admin123*</code>)</p>
        {err}
        <form method='post' action='/login'>
          <div class='form-group'><label for='email'>Correo electrónico</label><input id='email' name='email' type='email' required /></div>
          <div class='form-group'><label for='password'>Contraseña</label><input id='password' name='password' type='password' required /></div>
          <button id='btn-login' class='btn' type='submit'>Iniciar Sesión</button>
        </form>", auth: false);
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapPost("/login", async (HttpRequest req) =>
{
    var form = await req.ReadFormAsync();
    var email = form["email"].ToString();
    var pass = form["password"].ToString();
    if (email == "admin@bonstock.do" && pass == "Admin123*")
        return Results.Redirect("/dashboard");
    return Results.Redirect("/login?error=1");
});

app.MapGet("/dashboard", () =>
{
    var active = products.Where(p => p.Active).ToList();
    var low = active.Where(p => p.Stock <= p.MinStock).ToList();
    var lowRows = low.Any()
        ? string.Join("", low.Select(p => $"<tr><td>{p.Code}</td><td>{p.Name}</td><td>{p.Stock}</td><td>{p.MinStock}</td><td><span class='badge-low'>STOCK BAJO</span></td></tr>"))
        : "<tr><td colspan='5'>No hay productos en alerta de stock mínimo.</td></tr>";

    var html = Layout("Dashboard", $@"
        <h1>Panel General de Inventario</h1>
        <div class='cards'>
          <div class='card'><strong>Productos Activos</strong><h2>{active.Count}</h2></div>
          <div class='card'><strong>Alertas Stock Mínimo</strong><h2>{low.Count}</h2></div>
          <div class='card'><strong>Movimientos Registrados</strong><h2>{movements.Count}</h2></div>
        </div>
        <h2>Alertas de Reposición (Stock Mínimo)</h2>
        <table>
          <thead><tr><th>Código</th><th>Producto</th><th>Stock Actual</th><th>Mínimo</th><th>Estado</th></tr></thead>
          <tbody>{lowRows}</tbody>
        </table>");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/products", (HttpRequest req) =>
{
    var q = req.Query["q"].ToString().Trim().ToLower();
    var list = products.Where(p => p.Active && (string.IsNullOrEmpty(q) || p.Name.ToLower().Contains(q) || p.Code.ToLower().Contains(q))).OrderBy(p => p.Id).ToList();
    var rows = string.Join("", list.Select(p =>
    {
        var cat = categories.FirstOrDefault(c => c.Id == p.CategoryId)?.Name ?? "General";
        var badge = p.Stock <= p.MinStock ? "<span class='badge-low'>Bajo</span>" : "<span class='badge-ok'>Óptimo</span>";
        return $@"<tr>
          <td>{p.Code}</td><td>{p.Name}</td><td>{cat}</td><td>{p.Stock}</td><td>{p.MinStock}</td><td>{badge}</td>
          <td>
            <form method='post' action='/products/delete/{p.Id}' style='display:inline;'>
              <button class='btn btn-danger' type='submit'>Desactivar</button>
            </form>
          </td>
        </tr>";
    }));

    var html = Layout("Productos", $@"
        <div style='display:flex; justify-content:space-between; align-items:center;'>
          <h1>Catálogo de Productos</h1>
          <a class='btn' href='/products/create'>+ Nuevo Producto</a>
        </div>
        <form method='get' action='/products' style='margin: 12px 0; display:flex; gap:10px;'>
          <input name='q' placeholder='Buscar por código o nombre...' value='{q}' />
          <button class='btn btn-secondary' type='submit'>Filtrar</button>
        </form>
        <table>
          <thead><tr><th>Código</th><th>Nombre</th><th>Categoría</th><th>Stock</th><th>Mínimo</th><th>Estado</th><th>Acciones</th></tr></thead>
          <tbody>{rows}</tbody>
        </table>");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/products/create", () =>
{
    var opts = string.Join("", categories.Select(c => $"<option value='{c.Id}'>{c.Name}</option>"));
    var html = Layout("Nuevo Producto", $@"
        <h1>Registrar Nuevo Producto</h1>
        <form method='post' action='/products/create'>
          <div class='form-group'><label for='code'>Código</label><input id='code' name='code' required /></div>
          <div class='form-group'><label for='name'>Nombre</label><input id='name' name='name' required /></div>
          <div class='form-group'><label for='categoryId'>Categoría</label><select id='categoryId' name='categoryId'>{opts}</select></div>
          <div class='form-group'><label for='minStock'>Stock Mínimo</label><input id='minStock' name='minStock' type='number' value='10' min='1' required /></div>
          <button id='btn-save-product' class='btn' type='submit'>Guardar Producto</button>
        </form>");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapPost("/products/create", async (HttpRequest req) =>
{
    var form = await req.ReadFormAsync();
    var code = form["code"].ToString().Trim();
    var name = form["name"].ToString().Trim();
    int.TryParse(form["categoryId"], out int catId);
    int.TryParse(form["minStock"], out int minStock);

    if (!products.Any(p => p.Code.Equals(code, StringComparison.OrdinalIgnoreCase)))
    {
        products.Add(new Product(Interlocked.Increment(ref nextProdId), code, name, catId == 0 ? 1 : catId, 0, minStock <= 0 ? 5 : minStock, true));
    }
    return Results.Redirect("/products");
});

app.MapPost("/products/delete/{id:int}", (int id) =>
{
    var p = products.FirstOrDefault(x => x.Id == id);
    if (p != null) p.Active = false;
    return Results.Redirect("/products");
});

app.MapGet("/movements/entry", (HttpRequest req) =>
{
    var ok = req.Query.ContainsKey("ok")
        ? "<div class='alert-success' data-testid='movement-success'>Entrada registrada y stock actualizado correctamente.</div>"
        : "";
    var opts = string.Join("", products.Where(p => p.Active).Select(p => $"<option value='{p.Id}'>{p.Code} - {p.Name} (Actual: {p.Stock})</option>"));
    var html = Layout("Entrada de Inventario", $@"
        <h1>Registrar Entrada de Inventario</h1>
        {ok}
        <form method='post' action='/movements/entry'>
          <div class='form-group'><label for='productId'>Producto</label><select id='productId' name='productId'>{opts}</select></div>
          <div class='form-group'><label for='quantity'>Cantidad a Ingresar</label><input id='quantity' name='quantity' type='number' min='1' required /></div>
          <div class='form-group'><label for='notes'>Observación</label><input id='notes' name='notes' /></div>
          <button id='btn-submit-movement' class='btn' type='submit'>Registrar Entrada</button>
        </form>");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapPost("/movements/entry", async (HttpRequest req) =>
{
    var form = await req.ReadFormAsync();
    int.TryParse(form["productId"], out int prodId);
    int.TryParse(form["quantity"], out int qty);
    var notes = form["notes"].ToString();
    var p = products.FirstOrDefault(x => x.Id == prodId);
    if (p != null && qty > 0)
    {
        p.Stock += qty;
        movements.Add(new Movement(Interlocked.Increment(ref nextMovId), p.Code, p.Name, "ENTRADA", qty, notes, DateTime.Now));
    }
    return Results.Redirect("/movements/entry?ok=1");
});

app.MapGet("/movements/exit", (HttpRequest req) =>
{
    var msg = req.Query.ContainsKey("ok")
        ? "<div class='alert-success' data-testid='movement-success'>Salida registrada correctamente.</div>"
        : req.Query.ContainsKey("err")
            ? "<div class='alert-danger' data-testid='movement-error'>Error: La cantidad de salida supera el stock disponible.</div>"
            : "";
    var opts = string.Join("", products.Where(p => p.Active).Select(p => $"<option value='{p.Id}'>{p.Code} - {p.Name} (Disponible: {p.Stock})</option>"));
    var html = Layout("Salida de Inventario", $@"
        <h1>Registrar Salida de Inventario</h1>
        {msg}
        <form method='post' action='/movements/exit'>
          <div class='form-group'><label for='productId'>Producto</label><select id='productId' name='productId'>{opts}</select></div>
          <div class='form-group'><label for='quantity'>Cantidad a Despachar</label><input id='quantity' name='quantity' type='number' min='1' required /></div>
          <div class='form-group'><label for='notes'>Observación</label><input id='notes' name='notes' /></div>
          <button id='btn-submit-movement' class='btn' type='submit'>Registrar Salida</button>
        </form>");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapPost("/movements/exit", async (HttpRequest req) =>
{
    var form = await req.ReadFormAsync();
    int.TryParse(form["productId"], out int prodId);
    int.TryParse(form["quantity"], out int qty);
    var notes = form["notes"].ToString();
    var p = products.FirstOrDefault(x => x.Id == prodId);
    if (p == null || qty <= 0 || qty > p.Stock)
        return Results.Redirect("/movements/exit?err=1");

    p.Stock -= qty;
    movements.Add(new Movement(Interlocked.Increment(ref nextMovId), p.Code, p.Name, "SALIDA", qty, notes, DateTime.Now));
    return Results.Redirect("/movements/exit?ok=1");
});

app.MapGet("/suppliers", () =>
{
    var rows = string.Join("", suppliers.Select(s => $"<tr><td>{s.Id}</td><td>{s.Name}</td><td>{s.Email}</td><td>{s.Phone}</td></tr>"));
    var html = Layout("Proveedores", $@"
        <h1>Gestión de Proveedores</h1>
        <table>
          <thead><tr><th>ID</th><th>Empresa</th><th>Correo</th><th>Teléfono</th></tr></thead>
          <tbody>{rows}</tbody>
        </table>");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.Run("http://localhost:5000");

record Category(int Id, string Name);
record Supplier(int Id, string Name, string Email, string Phone);
record Movement(int Id, string ProductCode, string ProductName, string Type, int Quantity, string Notes, DateTime Date);
class Product(int id, string code, string name, int categoryId, int stock, int minStock, bool active)
{
    public int Id { get; set; } = id;
    public string Code { get; set; } = code;
    public string Name { get; set; } = name;
    public int CategoryId { get; set; } = categoryId;
    public int Stock { get; set; } = stock;
    public int MinStock { get; set; } = minStock;
    public bool Active { get; set; } = active;
}

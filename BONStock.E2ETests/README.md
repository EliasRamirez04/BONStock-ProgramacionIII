# BON Stock — Suite de Pruebas Automatizadas E2E (Selenium WebDriver + xUnit)

Proyecto de automatización de pruebas funcionales para validar los flujos críticos del Release 1.0 de **BON Stock** (Programación III — ITLA).

## Requisitos
- .NET 8 SDK
- Google Chrome instalado
- Aplicación web **BON Stock** ejecutándose en `http://localhost:5000` (o definir variable `BONSTOCK_BASE_URL`)

## Ejecución
```bash
dotnet restore
dotnet test --logger "console;verbosity=detailed"
```

Para ejecutar en modo headless (sin abrir ventana de navegador):
```bash
HEADLESS=true dotnet test --logger "console;verbosity=detailed"
```

## Cobertura de Casos Automatizados
- **CP-001 (HU-01):** Inicio de sesión exitoso con credenciales válidas.
- **CP-002 (HU-01):** Rechazo de inicio de sesión con credenciales inválidas.
- **CP-003 (HU-02):** Registro de nuevo producto y verificación en el catálogo.
- **CP-004 (HU-05):** Registro de entrada de inventario y confirmación de movimiento.
- **CP-005 (HU-06):** Validación de frontera bloqueando salidas mayores al stock disponible.

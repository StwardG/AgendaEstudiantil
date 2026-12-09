"""
Genera el PDF de la actividad «Consumir una API REST» a partir de api.html.

- Los fragmentos de código se leen de los archivos reales (app Xamarin y AgendaApi).
- Las pruebas con curl, el registro del servidor y la verificación final se leen
  de capturas_api/, donde quedaron guardados al probar la aplicación.

Uso:  python -E -s generar_pdf_api.py
"""
import html
import json
import tempfile
from datetime import datetime
from pathlib import Path

from generar_pdf import AQUI, agregar_pie, bloque, imprimir, segmento

SALIDA = AQUI.parent.parent / "García-Stward-Consumo de API REST en Xamarin.pdf"
TITULO = "Proyecto Xamarin: consumo de una API REST propia"
CAPTURAS = AQUI / "capturas_api"
API = "../AgendaApi/"
ANDROID = "../AgendaEstudiantil.Android/"


def fragmentos():
    return {
        "api_modelo": bloque(
            "AgendaApi/Models/Tarea.cs",
            segmento(API + "Models/Tarea.cs", "public class Tarea", "public bool Completada"),
            ["}"],
            separador=None,
        ),
        "api_contexto": bloque(
            "AgendaApi/Data/AgendaContext.cs (fragmento)",
            segmento(API + "Data/AgendaContext.cs", "public class AgendaContext", "public DbSet<Materia> Materias"),
            ["", "    // ... índice único en Materia.Nombre y método Sembrar() con datos iniciales ...", "}"],
            separador=None,
        ),
        "api_controlador": bloque(
            "AgendaApi/Controllers/TareasController.cs",
            segmento(API + "Controllers/TareasController.cs", "[ApiController]", "return NoContent();",
                     despues="public async Task<IActionResult> Delete"),
            ["    }", "}"],
            separador=None,
        ),
        "api_program": bloque(
            "AgendaApi/Program.cs (fragmentos)",
            segmento(API + "Program.cs", "builder.Services.AddControllers();", "opciones.UseSqlite"),
            [""],
            segmento(API + "Program.cs", "using (var scope = app.Services.CreateScope())", "}",
                     despues="AgendaContext.Sembrar(db);"),
            [""],
            segmento(API + "Program.cs", "app.UseSwagger();", "app.Run();"),
            separador=None,
        ),
        "xam_paquete": bloque(
            "AgendaEstudiantil.csproj y AgendaEstudiantil.Android.csproj",
            segmento("AgendaEstudiantil.csproj", '<PackageReference Include="Newtonsoft.Json"',
                     '<PackageReference Include="Newtonsoft.Json"'),
        ),
        "xam_manifest": bloque(
            "AgendaEstudiantil.Android/Properties/AndroidManifest.xml (fragmento)",
            segmento(ANDROID + "Properties/AndroidManifest.xml", "<application", "<application"),
        ),
        "xam_interfaz": bloque(
            "Data/IRepositorio.cs",
            segmento("Data/IRepositorio.cs", "public interface IRepositorio", "ObtenerMateriasAsync();"),
            ["}"],
            separador=None,
        ),
        "xam_servicio": bloque(
            "Servicios/ApiServicio.cs (fragmento)",
            segmento("Servicios/ApiServicio.cs", "public ApiServicio(string urlBase)", "return 1;",
                     despues="DeleteAsync"),
            ["}"],
            separador=None,
        ),
        "xam_app": bloque(
            "App.xaml.cs y Servicios/Configuracion.cs (fragmentos)",
            segmento("App.xaml.cs", "// Cliente de la API REST", "public static IRepositorio Repositorio"),
            ["", "// ---- Configuracion.cs ----"],
            segmento("Servicios/Configuracion.cs", '// Con "adb reverse', "public const string UrlPorDefecto"),
            separador=None,
        ),
        "xam_vista": bloque(
            "Views/InicioPage.xaml.cs – la vista solo conoce IRepositorio",
            segmento("Views/InicioPage.xaml.cs", "private async Task CargarTareasAsync()", "}",
                     despues="ActualizarResumen();"),
            ["}"],
            separador=None,
        ),
    }


def bloque_texto(texto):
    return f"<pre>{html.escape(texto)}</pre>"


def curl():
    pasos = json.loads((CAPTURAS / "curl.json").read_text(encoding="utf-8"))
    archivos = {p["archivo"]: p["contenido"] for p in pasos if "archivo" in p}
    partes = []
    for i, p in enumerate(q for q in pasos if "comando" in q):
        texto = "$ " + p["comando"] + "\n" + p["estado"]
        for c in p["cabeceras"]:
            if c.lower().startswith("location:"):
                texto += "\n" + c
        if p["cuerpo"]:
            texto += "\n\n" + p["cuerpo"]
        partes.append(f'<div class="paso"><div class="paso-titulo">{i + 1}. {html.escape(p["descripcion"])}</div>'
                      f'{bloque_texto(texto)}</div>')
    return {
        "{{CURL}}": "\n".join(partes),
        "{{NUEVA_JSON}}": bloque_texto("nueva.json\n" + archivos["nueva.json"]),
        "{{INVALIDA_JSON}}": bloque_texto("invalida.json\n" + archivos["invalida.json"]),
    }


def registro():
    # Solo la segunda prueba en el teléfono, después de corregir la app (desde las 21:14)
    lineas = [l.rstrip() for l in (CAPTURAS / "registro_servidor.txt").read_text(encoding="utf-8").splitlines()
              if l[:8] >= "21:14:00"]
    return bloque_texto("\n".join(lineas))


def verificacion():
    tareas = json.loads((CAPTURAS / "verificacion_tareas.json").read_text(encoding="utf-8"))
    filas = "".join(
        f"<tr><td>{t['id']}</td><td>{html.escape(t['titulo'])}</td><td>{html.escape(t['materia'])}</td>"
        f"<td>{datetime.fromisoformat(t['fechaEntrega']).strftime('%d/%m/%Y')}</td>"
        f"<td>{t['prioridad']}</td><td>{'true' if t['completada'] else 'false'}</td></tr>"
        for t in tareas)
    no_encontrada = (CAPTURAS / "verificacion_404.txt").read_text(encoding="utf-8").strip()
    return {"{{FILAS_VERIFICACION}}": filas, "{{RESPUESTA_404}}": html.escape(no_encontrada)}


def main():
    texto = (AQUI / "api.html").read_text(encoding="utf-8")
    for clave, codigo in fragmentos().items():
        texto = texto.replace("{{CODE:%s}}" % clave, codigo)
    reemplazos = {**curl(), "{{REGISTRO}}": registro(), **verificacion()}
    for marca, valor in reemplazos.items():
        texto = texto.replace(marca, valor)

    faltan = [l.strip() for l in texto.splitlines() if "{{" in l]
    if faltan:
        raise SystemExit("Marcadores sin reemplazar: " + "; ".join(faltan))

    texto = texto.replace("<head>", '<head>\n<base href="%s/">' % AQUI.as_uri(), 1)
    with tempfile.TemporaryDirectory() as tmp:
        crudo = Path(tmp) / "crudo.pdf"
        imprimir(texto, crudo)
        paginas = agregar_pie(crudo, SALIDA, TITULO)
    print(f"PDF generado: {SALIDA} ({paginas} páginas)")


if __name__ == "__main__":
    main()

"""
Genera el PDF de la actividad «Conexión a base de datos» a partir de bd.html.

- Los fragmentos de código se leen de los archivos reales del proyecto.
- El esquema y las filas de las tablas se leen de capturas_bd/agenda.db3,
  el archivo copiado desde el teléfono.
- Reutiliza la impresión y el pie de página de generar_pdf.py.

Uso:  python generar_pdf_bd.py
"""
import html
import sqlite3
import tempfile
from datetime import datetime, timedelta
from pathlib import Path

from generar_pdf import AQUI, agregar_pie, bloque, imprimir, segmento

SALIDA = AQUI.parent.parent / "García-Stward-Proyecto Xamarin conexion a base de datos.pdf"
TITULO = "Proyecto Xamarin: conexión a base de datos"
ARCHIVO_BD = AQUI / "capturas_bd" / "agenda.db3"


def fragmentos():
    return {
        "paquete": bloque(
            "AgendaEstudiantil.csproj y AgendaEstudiantil.Android.csproj",
            segmento("AgendaEstudiantil.csproj", '<PackageReference Include="Xamarin.Forms"',
                     '<PackageReference Include="sqlite-net-pcl"'),
        ),
        "modelos": bloque(
            "Models/Tarea.cs y Models/Materia.cs (fragmentos)",
            segmento("Models/Tarea.cs", '[Table("Tarea")]', "public string Prioridad"),
            segmento("Models/Tarea.cs", "// Propiedades calculadas", "public string FechaTexto"),
            [""] + segmento("Models/Materia.cs", '[Table("Materia")]', "public string Profesor"),
            separador="",
        ),
        "conexion": bloque(
            "Data/BaseDatos.cs – conexión y creación de tablas",
            segmento("Data/BaseDatos.cs", "public const string NombreArchivo", "conexion = new SQLiteAsyncConnection"),
            ["}", ""],
            segmento("Data/BaseDatos.cs", "private async Task InicializarAsync()", "await conexion.CreateTableAsync<Tarea>();"),
            ["", "    // ... si las tablas están vacías se insertan datos de ejemplo ..."],
            separador=None,
        ),
        "crud": bloque(
            "Data/BaseDatos.cs – operaciones sobre la tabla Tarea",
            segmento("Data/BaseDatos.cs", "public async Task<List<Tarea>> ObtenerTareasAsync()", "}",
                     despues=".ToListAsync();"),
            segmento("Data/BaseDatos.cs", "public async Task<int> GuardarTareaAsync", "}",
                     despues=": await conexion.UpdateAsync(tarea);"),
            segmento("Data/BaseDatos.cs", "public async Task<int> EliminarTareaAsync", "}",
                     despues="DeleteAsync(tarea);"),
            separador="",
        ),
        "app": bloque(
            "App.xaml.cs (fragmento)",
            segmento("App.xaml.cs", "private static BaseDatos baseDatos;", "public static BaseDatos BaseDatos"),
        ),
        "cargar": bloque(
            "Views/InicioPage.xaml.cs – lectura de la tabla",
            segmento("Views/InicioPage.xaml.cs", "private async Task CargarTareasAsync()", "cargando = false;"),
            ["}"],
            separador=None,
        ),
        "picker": bloque(
            "Views/NuevaTareaPage.xaml.cs (fragmentos)",
            segmento("Views/NuevaTareaPage.xaml.cs", "protected override async void OnAppearing()", "ObtenerMateriasAsync();"),
            ["}", "", "// ---- Botón Guardar ----"],
            segmento("Views/NuevaTareaPage.xaml.cs", "// INSERT en la tabla Tarea", "GuardarTareaAsync(tarea);"),
            separador=None,
        ),
        "basedatospage": bloque(
            "Views/BaseDatosPage.xaml.cs (fragmento)",
            segmento("Views/BaseDatosPage.xaml.cs", "var tareas = (await App.BaseDatos", "SetItemsSource(FilasMaterias, materias);"),
        ),
        "actualizar": bloque(
            "Views/InicioPage.xaml.cs – actualizar y eliminar",
            segmento("Views/InicioPage.xaml.cs", "private async void OnCompletadaCambiada", "}", despues="ActualizarResumen();"),
            segmento("Views/InicioPage.xaml.cs", "await App.BaseDatos.EliminarTareaAsync(tarea);", "tareas.Remove(tarea);"),
            separador="// ---- Dentro de OnEliminarInvoked, después de confirmar ----",
        ),
        "swipe": bloque(
            "Views/InicioPage.xaml – SwipeView de cada tarea",
            segmento("Views/InicioPage.xaml", "<SwipeView BackgroundColor", "</SwipeView.RightItems>"),
        ),
    }


def ticks_a_fecha(ticks):
    return (datetime(1, 1, 1) + timedelta(microseconds=ticks // 10)).strftime("%d/%m/%Y")


def formatear_sql(sql):
    """Indenta el CREATE TABLE que genera sqlite-net para que se lea mejor."""
    sql = sql.rstrip()
    if sql.endswith(")"):
        sql = sql[:-1].rstrip() + "\n)"
    return sql.replace('" (\n', '" (\n    ').replace(" ,\n", ",\n    ") + ";"


def tablas_bd():
    con = sqlite3.connect(ARCHIVO_BD)
    esquema = "\n\n".join(
        formatear_sql(s) for (s,) in con.execute(
            "SELECT sql FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' ORDER BY name DESC"))

    filas_tarea = "".join(
        f"<tr><td>{i}</td><td>{html.escape(t)}</td><td>{html.escape(m)}</td>"
        f"<td><code>{f}</code><br><small>{ticks_a_fecha(f)}</small></td><td>{p}</td><td>{c}</td></tr>"
        for i, t, m, f, p, c in con.execute(
            "SELECT Id, Titulo, Materia, FechaEntrega, Prioridad, Completada FROM Tarea ORDER BY Id"))

    filas_materia = "".join(
        f"<tr><td>{i}</td><td>{html.escape(n)}</td><td>{html.escape(p or '')}</td></tr>"
        for i, n, p in con.execute("SELECT Id, Nombre, Profesor FROM Materia ORDER BY Id"))

    secuencia = ", ".join(f"{n} = {s}" for n, s in con.execute("SELECT name, seq FROM sqlite_sequence"))
    con.close()
    return {
        "{{ESQUEMA}}": f"<pre>{html.escape(esquema)}</pre>",
        "{{FILAS_TAREA}}": filas_tarea,
        "{{FILAS_MATERIA}}": filas_materia,
        "{{SECUENCIA}}": html.escape(secuencia),
    }


def main():
    texto = (AQUI / "bd.html").read_text(encoding="utf-8")
    for clave, codigo in fragmentos().items():
        texto = texto.replace("{{CODE:%s}}" % clave, codigo)
    for marca, valor in tablas_bd().items():
        texto = texto.replace(marca, valor)

    faltan = [l for l in texto.splitlines() if "{{" in l]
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

"""
Genera el PDF de la actividad a partir de documento.html.

- Los fragmentos de código se leen de los archivos reales del proyecto.
- Si existe capturas/<pantalla>.png (login, inicio, nueva, perfil), se usa esa
  captura real en lugar de la vista previa dibujada en HTML.
- Agrega en cada página, abajo a la derecha, el nombre completo y el ID.

Uso:  python generar_pdf.py
"""
import html
import os
import re
import subprocess
import tempfile
from pathlib import Path

import fitz  # PyMuPDF

AQUI = Path(__file__).resolve().parent
PROYECTO = AQUI.parent / "AgendaEstudiantil"
SALIDA = AQUI.parent.parent / "García-Stward-Proyecto Xamarin vistas e interfaz de usuario.pdf"
PIE = "Stward Ivanovich García Gómez  |  ID: A00167645  |  Pág. {n}"

CHROME = [
    r"C:\Program Files\Google\Chrome\Application\chrome.exe",
    r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
]

CAPTURAS = {"login", "inicio", "nueva", "perfil"}


def segmento(archivo, inicio, fin, despues=None):
    """Devuelve las líneas desde la que contiene `inicio` hasta la que contiene `fin`."""
    lineas = (PROYECTO / archivo).read_text(encoding="utf-8").splitlines()
    a = next(i for i, l in enumerate(lineas) if inicio in l)
    b = a
    if despues:
        b = next(i for i in range(a, len(lineas)) if despues in lineas[i])
    b = next(i for i in range(b, len(lineas)) if fin in lineas[i])
    trozo = lineas[a:b + 1]
    sangria = min(len(l) - len(l.lstrip()) for l in trozo if l.strip())
    return [l[sangria:] for l in trozo]


def bloque(titulo, *partes, separador="..."):
    lineas = []
    for i, p in enumerate(partes):
        if i and separador is not None:
            lineas.append(separador)
        lineas.extend(p)
    texto = html.escape("\n".join(lineas))
    return f'<pre><b style="color:#6B7785">{html.escape(titulo)}</b>\n{texto}</pre>'


def fragmentos():
    return {
        "app": bloque(
            "App.xaml (fragmento)",
            segmento("App.xaml", '<Color x:Key="ColorPrimario">', '<Color x:Key="ColorExito">'),
        ),
        "login": bloque(
            "Views/LoginPage.xaml (fragmento)",
            segmento("Views/LoginPage.xaml", '<Frame Style="{StaticResource Tarjeta}">', "</Frame>"),
            segmento("Views/LoginPage.xaml", '<Button Text="Iniciar sesión"', "/>"),
            separador="",
        ),
        "inicio": bloque(
            "Views/InicioPage.xaml – plantilla de cada tarea",
            segmento("Views/InicioPage.xaml", '<Grid ColumnDefinitions="6,*,Auto"', "</Grid>"),
        ),
        "nueva": bloque(
            "Views/NuevaTareaPage.xaml y NuevaTareaPage.xaml.cs (fragmentos)",
            segmento("Views/NuevaTareaPage.xaml", '<Label Text="Materia"', "</StackLayout>"),
            segmento("Views/NuevaTareaPage.xaml.cs", "var tarea = new Tarea", "await Navigation.PopAsync();"),
            separador="// ---- Código del botón Guardar ----",
        ),
        "perfil": bloque(
            "Views/PerfilPage.xaml.cs (fragmento)",
            segmento("Views/PerfilPage.xaml.cs", "protected override void OnAppearing()", "}"
                     , despues="LabelProgreso.Text"),
        ),
        "modelo": bloque(
            "Models/Tarea.cs (fragmento)",
            segmento("Models/Tarea.cs", "public bool Completada", "}", despues="nameof(Estado)"),
            segmento("Models/Tarea.cs", "public Color ColorPrioridad", "}", despues="default:"),
            separador="",
        ),
    }


def preparar_html():
    texto = (AQUI / "documento.html").read_text(encoding="utf-8")

    for clave, codigo in fragmentos().items():
        texto = texto.replace("{{CODE:%s}}" % clave, codigo)

    reales = []
    for pantalla in CAPTURAS:
        captura = AQUI / "capturas" / f"{pantalla}.png"
        if captura.exists():
            reales.append(pantalla)
            texto = re.sub(
                r"<!--MOCK:%s-->.*?<!--/MOCK:%s-->" % (pantalla, pantalla),
                f'<img class="captura" src="capturas/{pantalla}.png">',
                texto, flags=re.S)
            tipo = "Captura de la aplicación en ejecución (Android)."
        else:
            tipo = "Vista previa del diseño."
        texto = texto.replace("{{TIPO:%s}}" % pantalla, tipo)

    base = '<base href="%s/">' % AQUI.as_uri()
    return texto.replace("<head>", "<head>\n" + base, 1), reales


def imprimir(html_texto, destino):
    chrome = next(c for c in CHROME if os.path.exists(c))
    with tempfile.TemporaryDirectory() as tmp:
        fuente = Path(tmp) / "documento.html"
        fuente.write_text(html_texto, encoding="utf-8")
        subprocess.run([
            chrome, "--headless=new", "--disable-gpu", "--no-pdf-header-footer",
            f"--user-data-dir={tmp}\\perfil", f"--print-to-pdf={destino}",
            fuente.as_uri(),
        ], check=True, capture_output=True, timeout=120)


def agregar_pie(origen, destino, titulo="Proyecto Xamarin: vistas e interfaz de usuario"):
    doc = fitz.open(origen)
    for n, pagina in enumerate(doc, start=1):
        ancho, alto = pagina.rect.width, pagina.rect.height
        margen = 18 / 25.4 * 72
        y = alto - 40
        pagina.draw_line((margen, y), (ancho - margen, y), color=(0.12, 0.23, 0.37), width=0.6)
        texto = PIE.format(n=n)
        largo = fitz.get_text_length(texto, fontname="helv", fontsize=8)
        pagina.insert_text((ancho - margen - largo, y + 13), texto,
                           fontname="helv", fontsize=8, color=(0.35, 0.35, 0.35))
    doc.set_metadata({
        "title": titulo,
        "author": "Stward Ivanovich García Gómez",
        "subject": "Programación IV – UNICARIBE",
    })
    doc.save(destino, garbage=3, deflate=True)
    return len(doc)


def main():
    html_texto, reales = preparar_html()
    with tempfile.TemporaryDirectory() as tmp:
        crudo = Path(tmp) / "crudo.pdf"
        imprimir(html_texto, crudo)
        paginas = agregar_pie(crudo, SALIDA)
    print(f"PDF generado: {SALIDA} ({paginas} páginas)")
    print("Capturas reales usadas:", ", ".join(sorted(reales)) or "ninguna (vistas previas del diseño)")


if __name__ == "__main__":
    main()

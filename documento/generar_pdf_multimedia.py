"""
Genera el PDF de la actividad «Reproducir un recurso multimedia» a partir de multimedia.html.

- Los fragmentos de código se leen de los archivos reales del proyecto.
- La información de los archivos y el estado del audio de Android se leen de
  capturas_media/, donde quedaron guardados al probar la app en el teléfono.

Uso:  python -E -s generar_pdf_multimedia.py
"""
import html
import tempfile
from pathlib import Path

from generar_pdf import AQUI, agregar_pie, bloque, imprimir, segmento

SALIDA = AQUI.parent.parent / "García-Stward-Reproduccion multimedia en Xamarin.pdf"
TITULO = "Proyecto Xamarin: reproducción de video y audio"
CAPTURAS = AQUI / "capturas_media"
SCRIPT = "../multimedia/crear_multimedia.py"
ANDROID = "../AgendaEstudiantil.Android/"


def fragmentos():
    return {
        "escenas": bloque(
            "multimedia/crear_multimedia.py (fragmentos)",
            segmento(SCRIPT, "ESCENAS = [", '"Para empezar, escribe tu usuario'),
            ["    # ... cinco escenas más ...", "]", ""],
            segmento(SCRIPT, 'destino = SALIDA / "tutorial_agenda.mp4"', "check=True)"),
            separador=None,
        ),
        "paquete": bloque(
            "AgendaEstudiantil.csproj y AgendaEstudiantil.Android.csproj",
            segmento("AgendaEstudiantil.csproj", '<PackageReference Include="Xamarin.CommunityToolkit"',
                     '<PackageReference Include="Xamarin.CommunityToolkit"'),
        ),
        "recursos": bloque(
            "AgendaEstudiantil.Android/AgendaEstudiantil.Android.csproj (fragmento)",
            segmento(ANDROID + "AgendaEstudiantil.Android.csproj", r"Resources\raw\tutorial_agenda.mp4",
                     r"Resources\drawable\portada_tutorial.jpg"),
        ),
        "xaml_video": bloque(
            "Views/MultimediaPage.xaml – video con portada",
            segmento("Views/MultimediaPage.xaml", '<Grid HeightRequest="185"', "</Grid>", despues="</Frame>"),
            ["</Grid>"],
            separador=None,
        ),
        "xaml_audio": bloque(
            "Views/MultimediaPage.xaml – reproductor de audio",
            segmento("Views/MultimediaPage.xaml", '<xct:MediaElement x:Name="Audio"', 'MediaFailed="OnMediaFallo" />'),
        ),
        "cs_alternar": bloque(
            "Views/MultimediaPage.xaml.cs – reproducir y pausar",
            segmento("Views/MultimediaPage.xaml.cs", "private const string ArchivoVideo", "private const string ArchivoAudio"),
            [""],
            segmento("Views/MultimediaPage.xaml.cs", "// Reproduce o pausa un medio", 'boton.Text = "❚❚  Pausar";'),
            ["}"],
            separador=None,
        ),
        "cs_progreso": bloque(
            "Views/MultimediaPage.xaml.cs – progreso, búsqueda y ciclo de vida",
            segmento("Views/MultimediaPage.xaml.cs", "protected override void OnAppearing()",
                     "if (Audio.Source != null) Audio.Pause();"),
            ["}", ""],
            segmento("Views/MultimediaPage.xaml.cs", "private void ActualizarReproductor", "estado.Text = medio.Source"),
            ["}", ""],
            segmento("Views/MultimediaPage.xaml.cs", "private void OnVideoBuscado", "arrastrando = false;"),
            ["}"],
            separador=None,
        ),
    }


def texto_archivo(nombre):
    return (CAPTURAS / nombre).read_text(encoding="utf-8-sig").strip()


def main():
    texto = (AQUI / "multimedia.html").read_text(encoding="utf-8")
    for clave, codigo in fragmentos().items():
        texto = texto.replace("{{CODE:%s}}" % clave, codigo)
    texto = texto.replace("{{ESTADO_AUDIO}}", "<pre>" + html.escape(texto_archivo("estado_audio.txt")) + "</pre>")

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

"""
Crea los recursos multimedia que reproduce la app (Resources/raw del proyecto Android):

- tutorial_agenda.mp4: video tutorial hecho con capturas reales de la app y narración.
- consejos_estudio.mp3: audio con consejos para organizar las tareas.

La voz se genera con la síntesis de voz de Windows (System.Speech, voz en español)
y el video se codifica con ffmpeg (paquete imageio-ffmpeg).

Uso:  pip install imageio-ffmpeg pillow
      python crear_multimedia.py
"""
import math
import struct
import subprocess
import tempfile
import wave
from pathlib import Path

import imageio_ffmpeg
from PIL import Image, ImageDraw, ImageFont

AQUI = Path(__file__).resolve().parent
RAIZ = AQUI.parent
DOCUMENTO = RAIZ / "documento"
SALIDA = RAIZ / "AgendaEstudiantil.Android" / "Resources" / "raw"
FFMPEG = imageio_ffmpeg.get_ffmpeg_exe()

ANCHO, ALTO = 1280, 720
NAVY, NAVY_OSCURO, ACENTO = (30, 58, 95), (21, 43, 71), (245, 166, 35)
TEXTO_SUAVE = (214, 226, 240)
FUENTE = "C:/Windows/Fonts/segoeui.ttf"
FUENTE_NEGRITA = "C:/Windows/Fonts/segoeuib.ttf"
FREC = 22050  # Hz de la voz sintetizada

# Escenas del video: (captura, etiqueta, título, texto en pantalla, narración)
ESCENAS = [
    (None, "", "Agenda Estudiantil", "Tutorial rápido de la aplicación",
     "Bienvenido a la Agenda Estudiantil, la aplicación que desarrollé en Programación cuatro "
     "con Zamarin Forms. En este video te muestro cómo usarla en menos de un minuto."),
    ("capturas/login.png", "Paso 1", "Inicia sesión",
     "Escribe tu usuario y tu contraseña, y pulsa «Iniciar sesión».",
     "Para empezar, escribe tu usuario y tu contraseña, y pulsa iniciar sesión."),
    ("capturas_api/inicio.png", "Paso 2", "Revisa tus tareas",
     "La pantalla principal muestra tus entregas pendientes y completadas.",
     "En la pantalla principal ves tus tareas pendientes y completadas. "
     "Los datos vienen de mi propia A P I REST."),
    ("capturas_api/nueva.png", "Paso 3", "Registra una tarea",
     "Escribe el título, elige la materia, la fecha y la prioridad, y guarda.",
     "Con el botón nueva tarea registras una entrega. Escribe el título, elige la materia, "
     "la fecha y la prioridad, y pulsa guardar."),
    ("capturas_bd/swipe.png", "Paso 4", "Completa o elimina",
     "Marca la casilla al terminar, o desliza la tarea a la izquierda para eliminarla.",
     "Marca la casilla cuando termines una tarea, o desliza hacia la izquierda para eliminarla."),
    ("capturas_api/perfil.png", "Paso 5", "Configura tu perfil",
     "Consulta tu progreso y elige si los datos vienen de la API o del teléfono.",
     "En tu perfil puedes ver tu progreso y elegir si los datos vienen de la A P I "
     "o de la base de datos del teléfono."),
    (None, "", "¡Éxito en tus estudios!", "Programación IV · UNICARIBE",
     "En recursos de clase encontrarás videos y audios como este. ¡Mucho éxito en tus estudios!"),
]

CONSEJOS = (
    "Consejos para organizar tus tareas. "
    "Primero: registra cada tarea el mismo día en que te la asignan, con su fecha de entrega. "
    "Así no dependes de tu memoria. "
    "Segundo: usa la prioridad. Empieza por las tareas marcadas como alta, aunque parezcan difíciles. "
    "Tercero: divide los proyectos grandes en partes pequeñas, y registra cada parte como una tarea. "
    "Cuarto: revisa tu agenda cada mañana y elige las tres tareas más importantes del día. "
    "Y quinto: cuando termines una tarea, márcala como completada. "
    "Ver tu progreso te motiva a seguir. "
    "Eso es todo. Organízate, y verás cómo mejoran tus resultados."
)


# ---------------------------------------------------------------- voz

def sintetizar(texto, destino):
    """Convierte texto en un WAV mono de 22 kHz con la voz en español de Windows."""
    texto_ps = texto.replace("'", "''")
    script = (
        "Add-Type -AssemblyName System.Speech;"
        "$s = New-Object System.Speech.Synthesis.SpeechSynthesizer;"
        "$v = $s.GetInstalledVoices() | Where-Object { $_.VoiceInfo.Culture.Name -like 'es-*' } | Select-Object -First 1;"
        "$s.SelectVoice($v.VoiceInfo.Name); $s.Rate = 0;"
        "$f = New-Object System.Speech.AudioFormat.SpeechAudioFormatInfo(22050, "
        "[System.Speech.AudioFormat.AudioBitsPerSample]::Sixteen, [System.Speech.AudioFormat.AudioChannel]::Mono);"
        f"$s.SetOutputToWaveFile('{destino}', $f); $s.Speak('{texto_ps}'); $s.Dispose()"
    )
    subprocess.run(["powershell", "-NoProfile", "-Command", script], check=True)


def leer_muestras(ruta):
    with wave.open(str(ruta)) as w:
        datos = w.readframes(w.getnframes())
    return list(struct.unpack("<%dh" % (len(datos) // 2), datos))


def guardar_wav(ruta, muestras):
    with wave.open(str(ruta), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(FREC)
        w.writeframes(struct.pack("<%dh" % len(muestras), *muestras))


def silencio(segundos):
    return [0] * int(FREC * segundos)


def campana(notas=(660, 880), duracion=0.35, volumen=6000):
    """Sonido corto de dos notas para el inicio y el final del audio."""
    muestras = []
    for f in notas:
        n = int(FREC * duracion)
        for i in range(n):
            envolvente = math.exp(-5 * i / n)
            muestras.append(int(volumen * envolvente * math.sin(2 * math.pi * f * i / FREC)))
    return muestras


# ---------------------------------------------------------------- imágenes

def fuente(tamano, negrita=False):
    return ImageFont.truetype(FUENTE_NEGRITA if negrita else FUENTE, tamano)


def fondo():
    img = Image.new("RGB", (ANCHO, ALTO), NAVY)
    d = ImageDraw.Draw(img)
    for y in range(ALTO):  # degradado vertical
        t = y / ALTO
        color = tuple(int(NAVY[i] * (1 - t) + NAVY_OSCURO[i] * t) for i in range(3))
        d.line([(0, y), (ANCHO, y)], fill=color)
    return img


def envolver(texto, letra, ancho_max, dibujo):
    lineas, actual = [], ""
    for palabra in texto.split():
        prueba = (actual + " " + palabra).strip()
        if dibujo.textlength(prueba, font=letra) <= ancho_max:
            actual = prueba
        else:
            lineas.append(actual)
            actual = palabra
    return lineas + [actual]


def logo(img, cx, cy, lado=150):
    d = ImageDraw.Draw(img)
    x0, y0 = cx - lado // 2, cy - lado // 2
    d.rounded_rectangle([x0, y0, x0 + lado, y0 + lado], radius=lado // 5, fill=(255, 255, 255))
    d.rounded_rectangle([x0 + 6, y0 + 6, x0 + lado - 6, y0 + lado - 6], radius=lado // 5 - 4, fill=NAVY)
    letra = fuente(int(lado * 0.42), True)
    d.text((cx, cy - lado * 0.06), "AE", font=letra, fill="white", anchor="mm")
    d.rounded_rectangle([x0 + lado * 0.22, y0 + lado * 0.72, x0 + lado * 0.78, y0 + lado * 0.78],
                        radius=4, fill=ACENTO)


def escena(captura, etiqueta, titulo, texto, numero, total):
    img = fondo()
    d = ImageDraw.Draw(img)

    if captura is None:  # portada o cierre
        logo(img, ANCHO // 2, 250)
        d.text((ANCHO // 2, 400), titulo, font=fuente(60, True), fill="white", anchor="mm")
        d.text((ANCHO // 2, 465), texto, font=fuente(30), fill=TEXTO_SUAVE, anchor="mm")
    else:
        tel = Image.open(DOCUMENTO / captura).convert("RGB")
        alto_tel = 600
        tel = tel.resize((int(tel.width * alto_tel / tel.height), alto_tel), Image.LANCZOS)
        x, y = 150, (ALTO - alto_tel) // 2 - 10
        marco = 10
        d.rounded_rectangle([x - marco, y - marco, x + tel.width + marco, y + alto_tel + marco],
                            radius=28, fill=(16, 18, 22))
        mascara = Image.new("L", tel.size, 0)
        ImageDraw.Draw(mascara).rounded_rectangle([0, 0, tel.width, tel.height], radius=20, fill=255)
        img.paste(tel, (x, y), mascara)

        tx = 560
        d.rounded_rectangle([tx, 190, tx + 130, 232], radius=21, fill=ACENTO)
        d.text((tx + 65, 211), etiqueta, font=fuente(22, True), fill=NAVY, anchor="mm")
        d.text((tx, 260), titulo, font=fuente(54, True), fill="white")
        letra = fuente(30)
        for i, linea in enumerate(envolver(texto, letra, 600, d)):
            d.text((tx, 350 + i * 44), linea, font=letra, fill=TEXTO_SUAVE)

    # puntos de avance y pie
    for i in range(total):
        cx = ANCHO // 2 - (total - 1) * 14 + i * 28
        d.ellipse([cx - 6, 650 - 6, cx + 6, 650 + 6], fill=ACENTO if i == numero else (90, 115, 145))
    d.text((ANCHO // 2, 690), "Agenda Estudiantil · Programación IV · UNICARIBE",
           font=fuente(18), fill=(150, 170, 195), anchor="mm")
    return img


# ---------------------------------------------------------------- ensamblado

def crear_video(tmp):
    imagenes, duraciones, voz = [], [], []
    for i, (captura, etiqueta, titulo, texto, narracion) in enumerate(ESCENAS):
        wav = tmp / f"voz_{i}.wav"
        sintetizar(narracion, wav)
        muestras = silencio(0.5) + leer_muestras(wav) + silencio(0.7)
        voz += muestras
        duraciones.append(len(muestras) / FREC)

        png = tmp / f"escena_{i}.png"
        escena(captura, etiqueta, titulo, texto, i, len(ESCENAS)).save(png)
        imagenes.append(png)

    guardar_wav(tmp / "narracion.wav", voz)

    entradas, filtros = [], []
    for i, (png, dur) in enumerate(zip(imagenes, duraciones)):
        entradas += ["-loop", "1", "-framerate", "30", "-t", f"{dur:.3f}", "-i", str(png)]
        filtros.append(f"[{i}:v]fade=t=in:st=0:d=0.35,fade=t=out:st={dur - 0.35:.3f}:d=0.35,format=yuv420p[v{i}]")
    filtros.append("".join(f"[v{i}]" for i in range(len(imagenes))) + f"concat=n={len(imagenes)}:v=1:a=0[video]")

    destino = SALIDA / "tutorial_agenda.mp4"
    subprocess.run([FFMPEG, "-y", "-loglevel", "error", *entradas, "-i", str(tmp / "narracion.wav"),
                    "-filter_complex", ";".join(filtros), "-map", "[video]", "-map", f"{len(imagenes)}:a",
                    "-c:v", "libx264", "-profile:v", "baseline", "-level", "3.1", "-crf", "26",
                    "-c:a", "aac", "-b:a", "96k", "-movflags", "+faststart", "-shortest", str(destino)],
                   check=True)
    # Portada que la app muestra antes de cargar el video (Resources/drawable)
    portada = SALIDA.parent / "drawable" / "portada_tutorial.jpg"
    portada.parent.mkdir(exist_ok=True)
    subprocess.run([FFMPEG, "-y", "-loglevel", "error", "-ss", "2", "-i", str(destino), "-frames:v", "1",
                    "-vf", "scale=640:360", "-q:v", "4", str(portada)], check=True)
    return destino, sum(duraciones)


def crear_audio(tmp):
    wav = tmp / "consejos.wav"
    sintetizar(CONSEJOS, wav)
    muestras = campana() + silencio(0.4) + leer_muestras(wav) + silencio(0.6) + campana((880, 660))
    guardar_wav(tmp / "consejos_final.wav", muestras)

    destino = SALIDA / "consejos_estudio.mp3"
    subprocess.run([FFMPEG, "-y", "-loglevel", "error", "-i", str(tmp / "consejos_final.wav"),
                    "-c:a", "libmp3lame", "-b:a", "96k", str(destino)], check=True)
    return destino, len(muestras) / FREC


def main():
    SALIDA.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory() as carpeta:
        tmp = Path(carpeta)
        video, dur_video = crear_video(tmp)
        escena(*ESCENAS[2][:4], 2, len(ESCENAS)).save(AQUI / "muestra_escena.png")
        audio, dur_audio = crear_audio(tmp)
    for archivo, dur in ((video, dur_video), (audio, dur_audio)):
        print(f"{archivo.name}: {dur:.1f} s, {archivo.stat().st_size / 1024:.0f} KB")


if __name__ == "__main__":
    main()

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AgendaEstudiantil.Data;
using AgendaEstudiantil.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AgendaEstudiantil.Servicios
{
    // Consume la API REST AgendaApi con HttpClient y JSON
    public class ApiServicio : IRepositorio
    {
        private readonly HttpClient cliente;

        public string Nombre => "API REST";
        public string UrlBase { get; }

        public ApiServicio(string urlBase)
        {
            UrlBase = urlBase.TrimEnd('/') + "/";
            cliente = new HttpClient
            {
                BaseAddress = new Uri(UrlBase),
                Timeout = TimeSpan.FromSeconds(10)
            };
            cliente.DefaultRequestHeaders.Add("X-Cliente", "AgendaEstudiantil-Xamarin");
        }

        // GET api/tareas
        public async Task<List<Tarea>> ObtenerTareasAsync()
        {
            string json = await cliente.GetStringAsync("api/tareas");
            return JsonConvert.DeserializeObject<List<Tarea>>(json);
        }

        // POST api/tareas si es nueva, PUT api/tareas/{id} si ya existe
        public async Task<int> GuardarTareaAsync(Tarea tarea)
        {
            var contenido = new StringContent(JsonConvert.SerializeObject(tarea), Encoding.UTF8, "application/json");

            if (tarea.Id == 0)
            {
                var respuesta = await cliente.PostAsync("api/tareas", contenido);
                respuesta.EnsureSuccessStatusCode();
                var creada = JsonConvert.DeserializeObject<Tarea>(await respuesta.Content.ReadAsStringAsync());
                tarea.Id = creada.Id;
            }
            else
            {
                var respuesta = await cliente.PutAsync("api/tareas/" + tarea.Id, contenido);
                respuesta.EnsureSuccessStatusCode();
            }
            return 1;
        }

        // DELETE api/tareas/{id}
        public async Task<int> EliminarTareaAsync(Tarea tarea)
        {
            var respuesta = await cliente.DeleteAsync("api/tareas/" + tarea.Id);
            respuesta.EnsureSuccessStatusCode();
            return 1;
        }

        // GET api/tareas?completada=true|false
        public async Task<int> ContarTareasAsync(bool completadas)
        {
            string json = await cliente.GetStringAsync("api/tareas?completada=" + (completadas ? "true" : "false"));
            return JsonConvert.DeserializeObject<List<Tarea>>(json).Count;
        }

        // GET api/materias
        public async Task<List<Materia>> ObtenerMateriasAsync()
        {
            string json = await cliente.GetStringAsync("api/materias");
            return JsonConvert.DeserializeObject<List<Materia>>(json);
        }

        // Petición GET sin convertir, para mostrar la respuesta tal como llega (vista API REST)
        public async Task<RespuestaApi> ConsultarAsync(string ruta)
        {
            var reloj = Stopwatch.StartNew();
            var respuesta = await cliente.GetAsync(ruta);
            string cuerpo = await respuesta.Content.ReadAsStringAsync();
            reloj.Stop();

            try
            {
                cuerpo = JToken.Parse(cuerpo).ToString(Formatting.Indented);
            }
            catch (JsonReaderException)
            {
                // Si no es JSON se muestra tal cual
            }

            return new RespuestaApi
            {
                Metodo = "GET",
                Ruta = ruta,
                Codigo = (int)respuesta.StatusCode,
                Estado = respuesta.ReasonPhrase,
                Milisegundos = reloj.ElapsedMilliseconds,
                Cuerpo = cuerpo
            };
        }
    }

    public class RespuestaApi
    {
        public string Metodo { get; set; }
        public string Ruta { get; set; }
        public int Codigo { get; set; }
        public string Estado { get; set; }
        public long Milisegundos { get; set; }
        public string Cuerpo { get; set; }
    }
}

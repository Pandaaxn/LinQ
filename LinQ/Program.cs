using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinQ
{
    /// <summary>
    /// DEGH- 24/03/2026
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
    }

    //Empleado
    public class Empleado
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaIngreso { get; set; }

        public Empleado(int id, string nombreCompleto, string puesto, DateTime fechaIngreso)
        {
            Id = id;
            NombreCompleto = nombreCompleto;
            Puesto = puesto;
            FechaIngreso = fechaIngreso;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"[{Id}] {NombreCompleto} - {Puesto}, Ingreso: {FechaIngreso.ToShortDateString()}");
        }
    }

    // Asistencia
    public class Asistencia
    {
        public int Id { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSalida { get; set; }

        public Asistencia(int id, int idEmpleado, DateTime fecha, DateTime horaEntrada)
        {
            Id = id;
            IdEmpleado = idEmpleado;
            Fecha = fecha;
            HoraEntrada = horaEntrada;
            HoraSalida = null;
        }

        public void RegistrarSalida()
        {
            HoraSalida = DateTime.Now;
        }

        public double CalcularHorasTrabajadas()
        {
            if (HoraSalida.HasValue)
                return (HoraSalida.Value - HoraEntrada).TotalHours;
            else
                return 0; // En curso
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine($"Asistencia {Id} - Empleado {IdEmpleado}, Fecha: {Fecha.ToShortDateString()}, Entrada: {HoraEntrada}, Salida: {(HoraSalida.HasValue ? HoraSalida.ToString() : "Pendiente")}");
        }
    }
}


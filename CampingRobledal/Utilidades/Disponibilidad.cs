using System;
using CampingRobledal.Datos;

namespace CampingRobledal.Utilidades
{
    /// <summary>Regla única de disponibilidad y solapamientos para calendario y formulario de reservas.</summary>
    public static class Disponibilidad
    {
        /// <summary>Indica si una reserva ocupa la noche del día indicado (solo Confirmada o CheckIn).</summary>
        public static bool OcupaNoche(Reserva r, DateTime dia)
        {
            if (r == null) return false;
            if (r.Estado != EstadoReserva.Confirmada && r.Estado != EstadoReserva.CheckIn) return false;
            DateTime fecha = dia.Date;
            return r.Entrada.Date <= fecha && fecha < r.Salida.Date;
        }

        /// <summary>Devuelve la primera reserva del alojamiento que ocupa la noche indicada, ignorando una opcional.</summary>
        public static Reserva ReservaQueOcupa(Alojamiento a, DateTime dia, Reserva ignorar = null)
        {
            if (a == null) return null;
            foreach (Reserva r in DatosPrueba.Reservas)
            {
                if (r == ignorar) continue;
                if (r.Alojamiento == a && OcupaNoche(r, dia)) return r;
            }
            return null;
        }

        /// <summary>Indica si alguna noche en [entrada, salida) está ocupada en ese alojamiento.</summary>
        public static bool HaySolapamiento(Alojamiento a, DateTime entrada, DateTime salida, Reserva ignorar = null)
        {
            if (a == null) return false;
            DateTime inicio = entrada.Date;
            DateTime fin = salida.Date;
            for (DateTime dia = inicio; dia < fin; dia = dia.AddDays(1))
            {
                if (ReservaQueOcupa(a, dia, ignorar) != null) return true;
            }
            return false;
        }
    }
}

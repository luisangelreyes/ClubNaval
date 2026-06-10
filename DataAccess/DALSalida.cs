using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;

namespace DataAccess
{
    public class DALSalida
    {
        public static bool Insertar(VOSalida salida)
        {
            var p = new List<Parametros>
            {
                new Parametros("@FechaHoraSalida", SqlDbType.DateTime, salida.FechaHoraSalida),
                new Parametros("@Destino", SqlDbType.VarChar, salida.Destino),
                new Parametros("@Estado", SqlDbType.VarChar, salida.Estado),
                new Parametros("@IdBarco", SqlDbType.Int, salida.IdBarco),
                new Parametros("@IdCapitan", SqlDbType.Int, salida.IdCapitan)
            };
            int rows = Consultas.EjecucionSinConsulta("SP_InsertarSalida", p);
            return rows == 1;
        }

        public static bool Finalizar(int idSalida, string estado)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdSalida", SqlDbType.Int, idSalida),
                new Parametros("@Estado", SqlDbType.VarChar, estado)
            };
            int rows = Consultas.EjecucionSinConsulta("SP_FinalizarSalida", p);
            return rows != 0;
        }

        public static List<VOSalidaExtendida> ConsultarPorEstado(string estado)
        {
            var p = new List<Parametros>
            {
                new Parametros("@Estado", SqlDbType.VarChar, estado)
            };
            DataTable tabla = Consultas.EjecucionConLlenado("SP_ConsultarSalidasPorEstadoExtendida", p);
            var lista = new List<VOSalidaExtendida>();
            foreach (DataRow fila in tabla.Rows)
                lista.Add(new VOSalidaExtendida(fila));
            return lista;
        }

        public static VOSalidaExtendida ConsultarPorId(int idSalida)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdSalida", SqlDbType.Int, idSalida)
            };
            DataTable tabla = Consultas.EjecucionConLlenado("SP_ConsultarSalidasPorIdExtendida", p);
            if (tabla.Rows.Count == 0) return null;
            return new VOSalidaExtendida(tabla.Rows[0]);
        }
    }
}
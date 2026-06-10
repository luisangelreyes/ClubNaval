using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;

namespace DataAccess
{
    public class DALBarco
    {
        public static bool Insertar(VOBarco barco)
        {
            var p = new List<Parametros>
            {
                new Parametros("@Matricula", SqlDbType.VarChar, barco.Matricula),
                new Parametros("@NoAmarre", SqlDbType.VarChar, barco.NoAmarre),
                new Parametros("@Nombre", SqlDbType.VarChar, barco.Nombre),
                new Parametros("@Cuota", SqlDbType.Decimal, barco.Cuota),
                new Parametros("@IdOwner", SqlDbType.Int, barco.IdPersona),
                new Parametros("@UrlFoto", SqlDbType.VarChar, barco.UrlFoto ?? "")
            };
            int rows = Consultas.EjecucionSinConsulta("SP_InsertarBarco", p);
            return rows == 1;
        }

        public static bool Actualizar(VOBarco barco)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdBarco", SqlDbType.Int, barco.IdBarco),
                new Parametros("@Matricula", SqlDbType.VarChar, barco.Matricula),
                new Parametros("@NoAmarre", SqlDbType.VarChar, barco.NoAmarre),
                new Parametros("@Nombre", SqlDbType.VarChar, barco.Nombre),
                new Parametros("@Cuota", SqlDbType.Decimal, barco.Cuota),
                new Parametros("@IdOwner", SqlDbType.Int, barco.IdPersona),
                new Parametros("@UrlFoto", SqlDbType.VarChar, barco.UrlFoto ?? ""),
                new Parametros("@Disponibilidad", SqlDbType.Bit, barco.Disponibilidad)
            };
            int rows = Consultas.EjecucionSinConsulta("SP_ActualizarBarco", p);
            return rows == 1;
        }

        public static bool Eliminar(int idBarco)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdBarco", SqlDbType.Int, idBarco)
            };
            int rows = Consultas.EjecucionSinConsulta("SP_EliminarBarco", p);
            return rows == 1;
        }

        public static List<VOBarco> ConsultarTodos(bool? disponibilidad)
        {
            var p = new List<Parametros>
            {
                new Parametros("@Disponibilidad", SqlDbType.Bit, (object)disponibilidad ?? DBNull.Value)
            };
            DataTable tabla = Consultas.EjecucionConLlenado("SP_ConsultarBarcos", p);
            var lista = new List<VOBarco>();
            foreach (DataRow fila in tabla.Rows)
                lista.Add(new VOBarco(fila));
            return lista;
        }

        public static VOBarco ConsultarPorId(int idBarco)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdBarco", SqlDbType.Int, idBarco)
            };
            DataTable tabla = Consultas.EjecucionConLlenado("SP_ConsultarBarcoPorId", p);
            if (tabla.Rows.Count == 0) return null;
            return new VOBarco(tabla.Rows[0]);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;

namespace DataAccess
{
    public class DALPersona
    {
        public static void Insertar(VOPersona persona)
        {
            var p = new List<Parametros>
            {
                new Parametros("@Nombre", SqlDbType.VarChar, persona.Nombre),
                new Parametros("@Direccion", SqlDbType.VarChar, persona.Direccion),
                new Parametros("@Telefono", SqlDbType.VarChar, persona.Telefono),
                new Parametros("@Correo", SqlDbType.VarChar, persona.Correo),
                new Parametros("@Cargo", SqlDbType.Int, persona.Cargo),
                new Parametros("@UrlFoto", SqlDbType.VarChar, persona.UrlFoto ?? "")
            };
            Consultas.EjecucionSinConsulta("SP_InsertarPersona", p);
        }

        public static void Actualizar(VOPersona persona)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdPersona", SqlDbType.Int, persona.IdPersona),
                new Parametros("@Nombre", SqlDbType.VarChar, persona.Nombre),
                new Parametros("@Direccion", SqlDbType.VarChar, persona.Direccion),
                new Parametros("@Telefono", SqlDbType.VarChar, persona.Telefono),
                new Parametros("@Correo", SqlDbType.VarChar, persona.Correo),
                new Parametros("@Cargo", SqlDbType.Int, persona.Cargo),
                new Parametros("@UrlFoto", SqlDbType.VarChar, persona.UrlFoto ?? ""),
                new Parametros("@Disponibilidad", SqlDbType.Bit, persona.Disponibilidad)
            };
            Consultas.EjecucionSinConsulta("SP_ActualizarPersona", p);
        }

        public static void Eliminar(int idPersona)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdPersona", SqlDbType.Int, idPersona)
            };
            Consultas.EjecucionSinConsulta("SP_EliminarPersona", p);
        }

        public static VOPersona ConsultarPorId(int idPersona)
        {
            var p = new List<Parametros>
            {
                new Parametros("@IdPersona", SqlDbType.Int, idPersona)
            };
            DataTable tabla = Consultas.EjecucionConLlenado("SP_ConsultarPersonaPorId", p);
            if (tabla.Rows.Count == 0) return null;
            return new VOPersona(tabla.Rows[0]);
        }

        public static List<VOPersona> ConsultarTodas(bool? disponibilidad)
        {
            var p = new List<Parametros>
            {
                new Parametros("@Disponibilidad", SqlDbType.Bit, (object)disponibilidad ?? DBNull.Value)
            };
            DataTable tabla = Consultas.EjecucionConLlenado("SP_ConsultarPersonas", p);
            var lista = new List<VOPersona>();
            foreach (DataRow fila in tabla.Rows)
                lista.Add(new VOPersona(fila));
            return lista;
        }

        public static List<VOPersona> ConsultarPorCargo(int cargo, bool? disponibilidad)
        {
            var p = new List<Parametros>
            {
                new Parametros("@Cargo", SqlDbType.Int, cargo),
                new Parametros("@Disponibilidad", SqlDbType.Bit, (object)disponibilidad ?? DBNull.Value)
            };
            DataTable tabla = Consultas.EjecucionConLlenado("SP_ConsultarPersonasPorCargo", p);
            var lista = new List<VOPersona>();
            foreach (DataRow fila in tabla.Rows)
                lista.Add(new VOPersona(fila));
            return lista;
        }
    }
}

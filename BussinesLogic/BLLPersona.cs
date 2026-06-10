using System;
using System.Collections.Generic;
using DataAccess;
using Entities;

namespace BussinesLogic
{
    public class BLLPersona
    {
        public static void Insertar(VOPersona persona)
        {
            try { DALPersona.Insertar(persona); }
            catch (Exception ex) { throw new ArgumentException("Error al insertar persona: " + ex.Message); }
        }

        public static void Actualizar(VOPersona persona)
        {
            try { DALPersona.Actualizar(persona); }
            catch (Exception ex) { throw new ArgumentException("Error al actualizar persona: " + ex.Message); }
        }

        public static void Eliminar(int idPersona)
        {
            try { DALPersona.Eliminar(idPersona); }
            catch (Exception ex) { throw new ArgumentException("Error al eliminar persona: " + ex.Message); }
        }

        public static VOPersona ConsultarPorId(int idPersona)
        {
            try { return DALPersona.ConsultarPorId(idPersona); }
            catch (Exception ex) { throw new ArgumentException("Error al consultar persona: " + ex.Message); }
        }

        public static List<VOPersona> ConsultarTodas(bool? disponibilidad = null)
        {
            try { return DALPersona.ConsultarTodas(disponibilidad); }
            catch (Exception ex) { throw new ArgumentException("Error al consultar personas: " + ex.Message); }
        }

        public static List<VOPersona> ConsultarPorCargo(int cargo, bool? disponibilidad = null)
        {
            try { return DALPersona.ConsultarPorCargo(cargo, disponibilidad); }
            catch (Exception ex) { throw new ArgumentException("Error al consultar por cargo: " + ex.Message); }
        }
    }
}
using System;
using System.Collections.Generic;
using DataAccess;
using Entities;

namespace BussinesLogic
{
    public class BLLBarco
    {
        public static bool Insertar(VOBarco barco)
        {
            try { return DALBarco.Insertar(barco); }
            catch (Exception ex) { throw new ArgumentException("Error al insertar barco: " + ex.Message); }
        }

        public static bool Actualizar(VOBarco barco)
        {
            try { return DALBarco.Actualizar(barco); }
            catch (Exception ex) { throw new ArgumentException("Error al actualizar barco: " + ex.Message); }
        }

        public static bool Eliminar(int idBarco)
        {
            try { return DALBarco.Eliminar(idBarco); }
            catch (Exception ex) { throw new ArgumentException("Error al eliminar barco: " + ex.Message); }
        }

        public static List<VOBarco> ConsultarTodos(bool? disponibilidad = null)
        {
            try { return DALBarco.ConsultarTodos(disponibilidad); }
            catch (Exception ex) { throw new ArgumentException("Error al consultar barcos: " + ex.Message); }
        }

        public static VOBarco ConsultarPorId(int idBarco)
        {
            try { return DALBarco.ConsultarPorId(idBarco); }
            catch (Exception ex) { throw new ArgumentException("Error al consultar barco: " + ex.Message); }
        }
    }
}
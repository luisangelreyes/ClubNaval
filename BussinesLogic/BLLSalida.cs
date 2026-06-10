using System;
using System.Collections.Generic;
using DataAccess;
using Entities;

namespace BussinesLogic
{
    public class BLLSalida
    {
        public static bool Insertar(VOSalida salida)
        {
            try { return DALSalida.Insertar(salida); }
            catch (Exception ex) { throw new ArgumentException("Error al insertar salida: " + ex.Message); }
        }

        public static bool Finalizar(int idSalida)
        {
            try { return DALSalida.Finalizar(idSalida, "FINALIZADA"); }
            catch (Exception ex) { throw new ArgumentException("Error al finalizar salida: " + ex.Message); }
        }

        public static List<VOSalidaExtendida> ConsultarPorEstado(string estado)
        {
            try { return DALSalida.ConsultarPorEstado(estado); }
            catch (Exception ex) { throw new ArgumentException("Error al consultar salidas: " + ex.Message); }
        }

        public static VOSalidaExtendida ConsultarPorId(int idSalida)
        {
            try { return DALSalida.ConsultarPorId(idSalida); }
            catch (Exception ex) { throw new ArgumentException("Error al consultar salida: " + ex.Message); }
        }
        public static bool Eliminar(int idSalida)
        {
            try { return DALSalida.Finalizar(idSalida, "ELIMINADA"); }
            catch (Exception ex) { throw new ArgumentException("Error al eliminar salida: " + ex.Message); }
        }
    }
}
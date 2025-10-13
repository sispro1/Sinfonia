using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Consolidacion
    {
        public int id_consolidacion { get;  set; }
        public DateTime fecha_registro { get; private set; }
        public int id_sucursal { get; private set; }
        public int id_autorizo { get; private set; }
        public DateTime fecha_registro_movimiento { get; private set; }

        public Consolidacion(int id_consolidacion, DateTime fecha_registro)
        {
            this.id_consolidacion = id_consolidacion;
            this.fecha_registro = fecha_registro;
        }
        public Consolidacion(int id_consolidacion, DateTime fecha_registro, int id_sucursal, int id_autorizo, string folio)
        {
            this.id_consolidacion = id_consolidacion;
            this.fecha_registro = fecha_registro;
            this.id_sucursal = id_sucursal;
            this.id_autorizo = id_autorizo;
            this.folio = folio;
        }

        public int idCaja { get; private set; }
        public int noCaja { get; private set; }
        public int totMov  { get; private set; }
        public string foliof { get; private set; }
        public string folio { get; private set; }
        public DateTime fecha_registro_max { get; private set; }
        public int idFacturacion { get; private set; }
        public int id_movimiento_almacen { get; private set; }

        public Consolidacion(int _idCaja, int no_caja, int _totMov, string _folio, DateTime _fechaRegistro, DateTime _fechaRegistroMax, DateTime _fechaRegistroMov, int _idMovimientoAlmacen)
        {
            this.idCaja = _idCaja;
            this.noCaja = no_caja;
            this.totMov = _totMov;
            this.folio = _folio;
            this.foliof = _folio;
            this.fecha_registro = _fechaRegistro;
            this.fecha_registro_max = _fechaRegistroMax;
            this.fecha_registro_movimiento = _fechaRegistroMov;
            this.id_movimiento_almacen = _idMovimientoAlmacen;
        }
        public Consolidacion(int _idCaja, int no_caja, int _totMov, string _foliof, string _folioi, DateTime _fechaRegistro, DateTime _fechaRegistroMax)
        {
            this.idCaja = _idCaja;
            this.noCaja = no_caja;
            this.totMov = _totMov;
            this.foliof = _foliof;
            this.folio = _folioi;
            this.fecha_registro = _fechaRegistro;
            this.fecha_registro_max = _fechaRegistroMax;
        }
        public Consolidacion(int _idCaja, int no_caja, int _totMov, string _foliof, string _folioi, DateTime _fechaRegistro, DateTime _fechaRegistroMax, int _idMovimientoAlmacen)
        {
            this.idCaja = _idCaja;
            this.noCaja = no_caja;
            this.totMov = _totMov;
            this.foliof = _foliof;
            this.folio = _folioi;
            this.fecha_registro = _fechaRegistro;
            this.fecha_registro_max = _fechaRegistroMax;
            this.id_movimiento_almacen = _idMovimientoAlmacen;
        }

        public Consolidacion(int _idCaja, int no_caja, int _totMov, string _foliof, string _folioi, DateTime _fechaRegistro, DateTime _fechaRegistroMax, DateTime _fechaRegistroMov)
        {
            this.idCaja = _idCaja;
            this.noCaja = no_caja;
            this.totMov = _totMov;
            this.foliof = _foliof;
            this.folio = _folioi;
            this.fecha_registro = _fechaRegistro;
            this.fecha_registro_max = _fechaRegistroMax;
            this.fecha_registro_movimiento = _fechaRegistroMov;
        }

        public Consolidacion(int _id_consolidacion, int _id_movimiento_almacen)
        {
            this.id_consolidacion = _id_consolidacion;
            this.id_movimiento_almacen = _id_movimiento_almacen;
        }
        public Consolidacion(int _id_consolidacion, int _id_movimiento_almacen, DateTime _fecha_registro_movimiento)
        {
            this.id_consolidacion = _id_consolidacion;
            this.id_movimiento_almacen = _id_movimiento_almacen;
            this.fecha_registro_movimiento = _fecha_registro_movimiento;
        }
    }
}

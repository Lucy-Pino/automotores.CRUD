using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace automotores.BACK
{
    public class Autos
    {
        public DataTable Lista { get; set; }
        public Autos()
        {
            /*MisAutos = new Auto[5];

            Auto aut1 = new Auto();
            aut1.Nombre = "Fiat";
            aut1.Precio = 500;
            aut1.Pintura = "Blanco";
            MisAutos[0] = aut1;

            Auto aut2 = new Auto();
            aut2.Nombre = "Chevrolet";
            aut2.Precio = 600;
            aut2.Pintura = "Negro";
            MisAutos[1] = aut2;

            Auto aut3 = new Auto();
            aut3.Nombre = "Peugeot";
            aut3.Precio = 750;
            aut3.Pintura = "Rojo";
            MisAutos[2] = aut3;

            Auto aut4 = new Auto();
            aut4.Nombre = "Ford";
            aut4.Precio = 850;
            aut4.Pintura = "Negro";
            MisAutos[3] = aut4;

            Auto aut5 = new Auto();
            aut5.Nombre = "nissan";
            aut5.Precio = 350;
            aut5.Pintura = "Blanco";
            MisAutos[4] = aut5;*/

            Lista = new DataTable("Autos");
            Lista.Columns.Add("Nombre");
            Lista.Columns.Add("Pintura");
            Lista.Columns.Add("Precio", typeof(decimal));

            CargarDesdeArchivo();
        }
        public void Insert(Auto auto)
        {
            Lista.Rows.Add(auto.Nombre, auto.Pintura, auto.Precio);
            GuardarEnArchivo();
        }

        public bool Actualizar(string nombre, string nuevaPintura, decimal nuevoPrecio)
        {
            foreach (DataRow row in Lista.Rows)
            {
                if (row["Nombre"].ToString().ToLower() == nombre.ToLower())
                {
                    row["Pintura"] = nuevaPintura;
                    row["Precio"] = nuevoPrecio;
                    GuardarEnArchivo();
                    return true;
                }
            }
            return false;
        }
        public bool Eliminar(string nombre)
        {
            foreach (DataRow row in Lista.Rows)
            {
                if (row["Nombre"].ToString().ToLower() == nombre.ToLower())
                {
                    Lista.Rows.Remove(row);
                    GuardarEnArchivo();
                    return true;
                }
            }
            return false;
        }
        public void GuardarEnArchivo()
        {
            Lista.WriteXml("Autos.xml");
        }

        public void CargarDesdeArchivo()
        {
            if (File.Exists("Autos.xml"))
                Lista.ReadXml("Autos.xml");
        }
        }
    }


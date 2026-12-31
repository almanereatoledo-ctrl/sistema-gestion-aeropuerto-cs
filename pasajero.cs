
using System;

namespace Aeropuerto
{
	
	public class Pasajero
	{   //atributos 
		private string dni,nombre,apellido;
		private int nroAsiento;
		private double precioAbonado;
		
		//constructor 
		public Pasajero(string dni,string nombre, string apellido, int nroAsiento, double precioAbonado)
		{
			this.dni=dni;
			this.nombre=nombre;
			this.apellido=apellido;
			this.nroAsiento=nroAsiento;
			this.precioAbonado=precioAbonado;
		}
		
		//propiedades 
		
		public string DNI{
			set{dni=value;}
			get{return dni;}
		}
		public string Nombre{
			set{nombre=value;}
			get{return nombre;}
		}
		public string Apellido{
			set{apellido=value;}
			get{return apellido;}
		}
		public int NroAsiento{
			set{nroAsiento=value;}
			get{return nroAsiento;}
		}
		public double PrecioAbonado{
			set{precioAbonado=value;}
			get{return precioAbonado;}
		}
		
		//metodos
		
		public void ConsultarPrecioAbonado(){
			
			Console.WriteLine(precioAbonado);
		}
		
	}
}

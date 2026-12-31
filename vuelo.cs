using System.Collections;
using System;

namespace Aeropuerto
{
	
	public class Vuelo
	{   //atributos 
		private int codigo, cupolibre, cantEscalas;
		private string origen, destino;
		private double duracion;
		private ArrayList pasajeros;
		
		//constructor
		public Vuelo(int codigo, int cupolibre, int cantEscalas,string origen,string destino,double duracion)
		{
			this.codigo=codigo;
			this.cupolibre=cupolibre;
			this.cantEscalas=cantEscalas;
			this.origen=origen;
			this.destino=destino;
			this.duracion=duracion;
			pasajeros=new ArrayList();
			}
		
		//propiedades
		public int Codigo{
			set{codigo=value;}
			get{return codigo;}
		
		}
		public int CupoLibre{
			set{cupolibre=value;}
			get{return cupolibre;}
		}
		public int CantEscalas{
			set{cantEscalas=value;}
			get{return cantEscalas;}
		}
		public string Origen{
			set{origen=value;}
			get{return origen;}
		}
		public string Destino{
			set{destino=value;}
			get{return destino;}
		}
		public double DuracionVuelo{
			set{duracion=value;}
			get{return duracion;}
			
		}
		public ArrayList Pasajeros{
			get{return pasajeros;}
		}
		
		//metodos 
		
		public void AgregarPasajero(Pasajero unPas){
			
			pasajeros.Add(unPas);
			
		}
		
		public void EliminarPasajero(Pasajero unPas){
			
			pasajeros.Remove(unPas);
		}
		public ArrayList ListarPasajeros(){
			
			return pasajeros;
		}
		public int ContarPasajeros(){
			
			return pasajeros.Count;
			
		}
		public Pasajero BuscarPasporDni(string dni){
			
			foreach (Pasajero p in pasajeros){
				
				if (p.DNI==dni){
					
					return p;
				}
			}
			return null; 
			
			}
		
			
		}
}


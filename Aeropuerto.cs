using System.Collections;
using System;

namespace Aeropuerto
{
	
	public class Aeropuerto
	{   //atributos 
		private string  nombre, ubicacion;
		private ArrayList vuelos;
		
		//constructor 
		public Aeropuerto(string nombre, string ubicacion){      
			
			this.nombre=nombre;
			this.ubicacion=ubicacion;
			vuelos=new ArrayList();
		}
		
		//propiedades
		public string Nombre{
			set{nombre=value;}
			get{return nombre;}
		}
		public string Ubicacion{
			set{ubicacion=value;}
			get{return ubicacion;}
		}
		public ArrayList Vuelos{
			get{return vuelos;}
		}
		
		//metodos
		public void AgregarVuelo(Vuelo UnVue){
			
			vuelos.Add(unVue);
		}
		
		public void EliminarVuelo(Vuelo unVue){
			
			vuelos.Remove(unVue);
		}
		
		public ArrayList ListarVuelos(){
			
			return vuelos;
		}
		
		public Vuelo BuscarVueloPorCodigo(int cod){
			
			foreach(Vuelo v in vuelos){
				
				if (v.Codigo==cod){
					return v;
				}
			}
			
			return null;
		}
		
		public void VuelosMasLLenos(){
			
			for(int i=0;i<vuelos.Count-1;i++){
				
				for(int j=0;j<vuelos.Count-1-i;j++){
					
					Vuelo vuelo1=(Vuelo)vuelos[j];					
					Vuelo vuelo2=(Vuelo)vuelos[j+1];	
						
						if (vuelo1.CupoLibre>vuelo2.CupoLibre){
						
						vuelos[j]=vuelo2;
						vuelos[j+1]=vuelo1;
					}
				}
					
			}
			
			Console.WriteLine("vuelos más llenos ");
				foreach(Vuelo v in vuelos){
				
				Console.WriteLine(v);
			}
		}

		
	}

}


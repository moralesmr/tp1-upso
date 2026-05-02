using System;

/*
Liga deportiva C#

El presidente de una asociación deportiva local nos ha solicitado el desarrollo de una aplicación para gestionar la información de su liga.
Actualmente, la liga presenta problemas en:
 - El control de jugadores habilitados para competir
 - La organización de equipos por categoría
 - La generación de listados confiables para control administrativo.
Por este motivo, requiere un sistema que permita administrar jugadores 
y equipos, validando la información 
y generando reportes útiles para la toma de decisiones.

Objetivos del sistema
Desarrollar una aplicación que permita:
 - Gestionar equipos y jugadores (ABM)
 - Validar datos ingresados por el usuario
 - Generar listados según distitntos criterios

Estructura de la liga
----------------------

La liga se organiza en las siguientes categorías:
 - Infantiles(h / 13)
 - Cadetes(13 ~16)
 - Juveniles(16~18)
 - Primera(+18)
 - Veteranos(+35)

Condiciones:
------------
- Un club puede tener múltiples equipos por categoría
los equipos se nombran automáticamente:
Ejemplo: “Club Norte A”, “Club Norte B”, etc.
- Cada equipo pertenece a una única categoría

Gestión de jugadores
--------------------
Cada jugador debe tener:
 - DNI(único)
 - Nombre
 - Apellido
 - Edad
 - Equipo/s asignado/s 
 - Seguro (Si/No)
 - Afiliación (Si/No)

Reglas:
-------
**No se permiten DNIs duplicados
**La edad del jugador debe ser coherente con la categoría del equipo
**Un jugador puede estar en más de un equipo dentro del mismo club siempre que la edad se lo permita
**No se permite eliminar un equipo que tenga jugadores asignados
**Un equipo debe tener al menos 9 jugadores (excepto categoría veteranos que el mínimo es 10)
**El sistema debe poder detectar y reportar equipos que no cumplen con este requisito

Funcionalidades Base (obligatorias)
-----------------------------------
- ABM de Equipos
        * Alta (con asignación automática de nombre)
        * Baja
        * Modificación
        
- ABM de Jugadores
        * Alta (con validaciones)
        * Baja
        * Modificación

Tema B – Control Organizativo de Equipos
------------------------------------------
El cliente necesita evaluar la estructura de sus equipos.

* Funcionalidades
    - Listar jugadores afiliados
    - Listar jugadores por:
        * Equipo o
        * Club

* Reportes adicionales
    - Cantidad de jugadores por equipo
    - Equipo con mayor cantidad de jugadores
    - Equipos que no alcanzan el cupo mínimo requerido
    - Equipos sin jugadores
*/

namespace TP1
{
    internal class Program
    {
        /*Gestión de jugadores
         * --------------------
         * Cada jugador debe tener:
         *  - DNI(único)
         *  - Nombre
         *  - Apellido
         *  - Edad
         *  - Equipo/s asignado/s 
         *  - Seguro(Si/No)
         *  - Afiliación(Si/No)
         */

        class Jugador
        {
            public int DNI;
            public string Nombre;
            public string Apellido;
            public int Edad;
            public List<string> Equipos;
            public bool Seguro;
            public bool Afiliado;
        }

        static List<Jugador> jugadores = new List<Jugador>();

        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenido al sistema de gestión de liga deportiva del GRUPO 33");
            while (true)
            {
                Console.WriteLine("--> Por favor elija una opción:");
                Console.WriteLine("1 - ABM - Equipos");
                Console.WriteLine("2 - ABM - Jugadores");
                Console.WriteLine("3 - Funcionalidades");
                Console.WriteLine("4 - Reportes adicionales");
                Console.WriteLine("-------------------------");
                var opcion = Console.ReadLine();
                Console.WriteLine("Usted ingresó: " + opcion);
                Console.WriteLine("-------------------------");

                if (opcion == "1")
                {
                    Console.WriteLine("1 - ABM - Equipos");
                    //ACA VA ALTA - BAJA - MODIFICACIÓN DE EQIOPOS

                    Console.WriteLine("-------------------------");

                }

                if (opcion == "2")
                {
                    Console.WriteLine("'Alta, baja y modificación de Jugadores'");
                    //ACA VA ALTA - BAJA - MODIFICACIÓN DE JUGADORES
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Elija una opción:");
                    Console.WriteLine("1 - Dar de alta ");
                    Console.WriteLine("2 - Dar de baja ");
                    Console.WriteLine("3 - Modificar ");
                    Console.WriteLine("4 - Salir ");
                    Console.WriteLine("-------------------------");
                    var ambjugador = Console.ReadLine();
                    Console.WriteLine("Usted ingresó: " + ambjugador);
                    Console.WriteLine("-------------------------");

                    if (ambjugador == "1")
                    {
                        //ACA VA ALTA DE JUGADORES
                        Console.WriteLine("Alta de jugadores");
                        Jugador jugador1 = new Jugador();

                        Console.WriteLine("Ingrese el DNI del jugador:");
                        jugador1.DNI = int.Parse(Console.ReadLine());

                        //VALIDACIÓN DE DNI
                        bool existe = false;
                        foreach (var j in jugadores)
                        {
                            if (j.DNI == jugador1.DNI)
                            {
                                existe = true;
                                break;
                            }
                        }

                        if (existe)
                        {
                            Console.WriteLine("El DNI ya está cargado");
                            Console.WriteLine("--------------------------------");

                            continue;
                        }

                        //INGRESO DE NOMBRE
                        Console.WriteLine("Ingrese el nombre del jugador:");
                        jugador1.Nombre = Console.ReadLine();

                        //INGRESO DE APELLIDO
                        Console.WriteLine("Ingrese el apellido del jugador:");
                        jugador1.Apellido = Console.ReadLine();

                        //INGRESO DE EDAD
                        Console.WriteLine("Ingrese la edad del jugador:");
                        jugador1.Edad = int.Parse(Console.ReadLine());

                        //INICIALIZAR LISTA PARA LOS EQUIPOS
                        jugador1.Equipos = new List<string>();

                        Console.WriteLine("Cantidad de equipos asignados:");
                        int cantidad = int.Parse(Console.ReadLine());

                        for (int i = 0; i < cantidad; i++)
                        {
                            Console.Write("Ingrese el nombre del ");
                            Console.Write("equipo " + (i + 1) + ":");
                            string equipo = Console.ReadLine();
                            jugador1.Equipos.Add(equipo);

                        }

                        //SEGURO
                        while (true)
                        {
                            Console.Write("Tiene seguro? S/N: ");
                            string seguro = Console.ReadLine().ToUpper();

                            if (seguro == "S")
                            {
                                jugador1.Seguro = true;
                                break;
                            }
                            else if (seguro == "N")
                            {
                                jugador1.Seguro = false;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Ingrese S o N");
                            }
                        }

                        //AFILIADO
                        while (true)
                        {
                            Console.Write("Está afiliado? S/N: ");
                            string afiliado = Console.ReadLine().ToUpper();

                            if (afiliado == "S")
                            {
                                jugador1.Afiliado = true;
                                break;
                            }
                            else if (afiliado == "N")
                            {
                                jugador1.Afiliado = false;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Ingrese S o N");
                            }
                        }
                        jugadores.Add(jugador1);

                        Console.WriteLine("-------------------------");
                        Console.WriteLine("Jugador agregado correctamente");
                        Console.WriteLine("-------------------------");
                    }

                    else if (ambjugador == "2")
                    {
                        //ACA VA BAJA DE JUGADORES
                        Console.WriteLine("Baja de jugadores");
                        Console.WriteLine("Ingrese el DNI del jugador a eliminar :");
                        int dni = int.Parse(Console.ReadLine());

                        Jugador jugadorAEliminar = null;

                        //BUSCAMOS JUGADOR
                        foreach (var j in jugadores)
                        {
                            if (j.DNI == dni)
                            {
                                jugadorAEliminar = j;
                                break;
                            }
                        }

                        if (jugadorAEliminar == null)
                        {
                            Console.WriteLine("-------------------------");
                            Console.WriteLine("No se encontró ningun jugador con ese DNI");
                            Console.WriteLine("-------------------------");

                            continue;
                        }
                        else
                        {
                            Console.WriteLine("Jugador: " + jugadorAEliminar.Nombre + jugadorAEliminar.Apellido);
                            Console.Write("¿Seguro que querés eliminarlo? (S/N): ");
                            string confirmacion = Console.ReadLine().ToUpper();

                            if (confirmacion == "S")
                            {
                                jugadores.Remove(jugadorAEliminar);
                                Console.WriteLine("Jugador eliminado correctamente");
                            }
                            else
                            {
                                Console.WriteLine("Operación cancelada");
                            }
                        }

                        Console.WriteLine("-------------------------");

                    }
                    else if (ambjugador == "3")
                    {
                        //ACA VA LAS MODIFICACIONES


                    }
                    else if (ambjugador == "4")
                    {
                        Console.WriteLine("4 - Salir");
                        //ACA Sale
                        break;
                        Console.WriteLine("-------------------------");

                    }
                    else
                    {
                        Console.WriteLine(ambjugador + ",no es un ingreso válido.");
                        Console.WriteLine("-------------------------");
                    }
                    Console.WriteLine("-------------------------");
                }
                else if (opcion == "3")
                {
                    Console.WriteLine("3 - Funcionalidades");
                    //ACA VAN LAS FUNCIONALIDADES
                    Console.WriteLine("-------------------------");


                }

                else if (opcion == "4")
                {
                    Console.WriteLine("4 - Reportes adicionales");
                    //ACA VAN LOS REPORTES ADICIONALES
                    Console.WriteLine("-------------------------");

                }
                else
                {
                    Console.WriteLine(opcion + ",no es un ingreso válido.");
                    Console.WriteLine("-------------------------");
                }

            }

        }

    }
}

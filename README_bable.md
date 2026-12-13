# AytoCaceres - Buscador de Datos de Contacto

## Descripción
Esta ferramenta permite buscar y mostrar los datos de contacto y les persones de referencia del Ayuntamientu de Cáceres. Está compuesta por dues versiones:

- **Versión Windows (.NET)**: Una aplicación en C# que se ejecuta nel framework .NET
- **Versión Linux (Java)**: Una aplicación Java que se ejecuta en cualquier sistema Linux cola instalación de JDK

## Versiones Disponibles

### .NET (Windows)
Proyecto en C# utilizando .NET 10.0. Ejecutar con:
```
cd dotnet/AytoCaceresWindows
dotnet run
```

### Java (Linux)
Proyecto en Java. Compilar y ejecutar:
```
cd java/AytoCaceresLinux
javac AytoCaceresLinux.java
java AytoCaceresLinux
```

## Funcionalidaes
- Muestra nomes de persones de referencia
- Muestra puestes nel ayuntamiento
- Proporciona direiciones de email
- Muestra números de teléfonu
- Datos simulados pa demostración (para usu real integrar cola APIs oficiales)

## Idiomas Soportaos
Les guíes didáctiques están disponibles nos siguientes idiomes:
- [Español](Guia_espanol.md)
- [English](README_english.md)
- [Euskera](README_euskera.md)
- [Bable](README_bable.md) (esta guía)

## Llicencia
MIT

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.

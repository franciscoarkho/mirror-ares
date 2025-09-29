# ARES

## 1. Despliegue PRD

> **IMPORTANTE**
>
> El despliegue en PRD de esta versión contempla:
> - Actualizar base de datos
> - Despliegue de aplicación web Beta
> - Despliegue de servicio web Beta

### 1.1 Getting Started


Versión de esta compilación: **V2.5.0**

La siguiente aplicación está desarrollada en ASP.NET con Framework 4.5 en lenguaje C#. (se utilizó IDE Visual Studio Community 2017 V15.2)

En términos generales, la solución contempla varios proyectos de los cuales se cuenta con:
- **cbbAreasWS** (debiese llamarse cbbAresWS) --> Web Service
- **CBB-ARES** --> Aplicación Web
- **cbb-ares.DistribQuerys** --> Librería para consultas distribuidas
- **PoblarBD** --> Aplicación desarrollada para la migración histórica de datos desde la base de datos de CmdSeries a la de ARES

> Para hacer un despliegue de ARES, se debe montar la solución, compilar y publicar el proyecto requerido.
En el caso de este repositorio, cada vez que se genera una etiqueta, se sube adicionalmente, en una carpeta llamada "publicaciónWeb", el resultado de una Publicación tanto del proyecto Web como del Servicio Web. Así, se evita la creación del ambiente de desarrollo para realizar la compilación y publicación del proyecto.

##### Obtener Proyectos desde Git de la rama con las siglas PRD_ + la versión.

```shell
http://git.cbb.cl:81/Estrategia-TI/ARES_V2/src/PRD_V2.5.0
```

**Antecedentes del ambiente PRD**
* Servidor web: 10.180.0.6 (APLDMZTIC01-V)
* Servidor base datos: 10.180.7.7 (SQLTIC01-V)

###### Base de datos

* Servidor: Microsoft SQL Server 2012 (SP3) - Standard Edition (64-bit) 
* Instancia: SQLTIC01-V
* Nombre base de datos: AresBD
* Usuario: e-aresdmz
* Clave: *******


###### Aplicación web 

* Ruta file system: _G:\wwwroot\ARESBETA\_V2.5_
* IIS (v6.2):
- Sitio web: _ARESBETA_
    - Application Pool: _ARESBETA_
        - .NET CLR Version: 4.0.30319
        - Managed pipeline mode: Integrade


###### Servicio web 
* Ruta file system: _G:\wwwroot\ARESBETAWS_
* IIS (v6.2):
    - Sitio web: _ARESBETAWS_
    - Application Pool: _ARESBETAWS_
        * .NET CLR Version: 4.0.30319
        * Managed pipeline mode: Integrade
    - Autenticación: _Básica_
        * Los usuarios deben estar previamente creados como cuentas de servicio en el servidor, con su contraseña que nunca expira y que el usuario no la puede modificar. Los usuarios deben pertenecer al grupo de usuarios "ARES_WS"



##### Actualización base de datos

> El script a ejecutar realiza:
> - Modificación de la tabla Muestra
>

```shell
1.- Haga un respaldo de la base de datos antes de ejecutar el script.
2.- Descargue el script desde http://git.cbb.cl:81/Estrategia-TI/ARES_V2/src/PRD_V2.5.0/Script/Creacion_Indices_Consultas.sql
3.- En una consola de SQL, ejecute el script
```


En caso de error analizar el tipo de error para determinar si aplica alguna corrección y volver a ejecutar o hacer rollback restaurando el respaldo recientemente generado.


##### Despliegue Aplicación Web Beta

```shell
1.- Se creará un sitio paralelo en el ambiente productivo
2.- Obtenga los archivos desde el GIT, en particular los ubicados en http://git.cbb.cl:81/Estrategia-TI/ARES_V2/src/PRD_V2.5.0/Compilado/WebApp
3.- Copie los archivos del GIT en en la ruta física (Sitio Beta paralelo al Sitio Productivo) del servidor para el sitio web
4.- Copiar el archivo web.config directamente del sitio PRD
5.- Inicie el sitio web en el IIS 
```

Si todo sale bien hasta este paso, probar el despliegue del sitio en (URL del sitio paralelo) utilizando AdminAres / AdminAres1234! como credenciales

---------------------


##### Despliegue Servicio Web Beta

```shell
1.- Se creará un sitio paralelo en el ambiente productivo
2.- Obtenga los archivos desde el GIT, en particular los ubicados en http://git.cbb.cl:81/Estrategia-TI/ARES_V2/src/PRD_V2.5.0/Compilado/WebService
3.- Copie los archivos del GIT en en la ruta física del servidor para el servicio web beta
4.- Copiar el archivo web.config directamente del sitio PRD
5.- Inicie el nuevo sitio web en el IIS 
```

Si todo sale bien hasta este paso, probar el despliegue del sitio en (URL del sitio paralelo) utilizando ARES\_WService_IDIEM / \_*L@bMEIDI como credenciales

---------------------

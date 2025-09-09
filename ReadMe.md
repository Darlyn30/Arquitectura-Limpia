# 🏗️ Arquitectura Limpia - Apuntes del Curso

Este documento contiene mis notas sobre **Arquitectura Limpia** y cómo aplicarla en el desarrollo de software.

---

## 📌 Introducción

- Aqui vimos que es la arquitectura y sus ventajas y desveentajas
- Los Diferentes tipos de arquitectura como la monolotica
![arquitectura_monolitica](./imgs/arquitectura_monolitica_three.png)
en capas
![arquitectura_en_capas](./imgs/arquitectura_en_capas_three.png)
arquitectura limpia
![arquitectura_limpia_three](./imgs/arquitectura_limpia_three.png)
---

## 🧩 Capa de Dominio

- Contiene las **entidades** y algunas reglas de negocio simples.
![entidad](./imgs/ejemplo_entidad.png)
- No depende de ninguna otra capa.
- Aprendimos a hacer pruebas a nuestras entidades como a nuestras reglas de negocio
![img_test](./imgs/test1.png)
- Creamos una exception Personalizada, para que todas las exepciones de esta capa vayan alla
![excepcion_regla_de_negocio](./imgs/excepcion_regla_de_negocio.png)
- Aprendimos a usar objetos de valor digase cuando se rompe una regla de negocio saltamos a nuestra excepcion personalizada
![objeto_de_valor](./imgs/objeto_de_valor_1.png)
![objeto_de_valor](./imgs/objeto_de_valor_2.png)
---

## ⚙️ Capa de Aplicación

- Contiene los **casos de uso**.
- Depende solo de la capa de dominio.
- Introduccion a **CQRS** (COMMAND-QUERY)
- Esto nos facilita a tener el codigo mas organizado y siempre manteniendo el **SRP(Single Responsability Principle)**
- Un Codigo siempre facil de mantener y escalar, cualquier cambio que necesitemos vamos o a comandos o a consultas, ya que el CQRS es un patron
de arquitectura de comandos y consultas
- Vimos de cerca el patron Unit of Work
Esto sirve para que en caso de que un proceso PUEDA fallar, solamente, no suceda, conocido como **TRANSACTION** en **SQL**
- Trabajamos tambien con lo que es excepcion de validaciones
![validador_de_crear_consultorio](./imgs/validadorDeCrearConsultorio.png)
![validador_de_crear_consultorio](./imgs/uso_de_validador_de_crear_consultorio.png)
- Creamos unos test para los casos de uso
![pruebas_casos_de_uso_ejemplo](./imgs/pruebas_casos_de_uso_ejemplo.png)
- Introduccion al patron mediador **Mediator**
En los casos de uso nos viene bien, ya que solo teniendo un mediador podemos tener multiples casos de uso
- Implementar un Registrador de dependencias asi no tenemos que registrar todos los servicios en program o startup
![registrador_de_servicios](./imgs/registrador%20de%20servicios.png)

---

## 🗄️ Capa de Infraestructura

- Implementa los contratos definidos en la capa de aplicación que conducen a los repositorios. 
- En este proyecto la implementacion de esta capa fue sencilla
- Agregamos la conexion a la base de datos y los servicios correspondientes a infrastructura en este caso estamos trabajando con persistencia
![persistencia](./imgs/registro_servicios_persistencia.png)
- Tambien esta capa es la que contiene nuestro contexto
![contexto](./imgs/contexto.png)
- y ahora las configuraciones de las entidades con Code First, en lugar de tenerla en el mismo contexto
![config_entidades](./imgs/config_entidades.png)


---

## 🌐 Capa de Presentación (Web API)

- Exposición de los casos de uso al mundo exterior.
- Es la capa que se encarga de que nos podamos comunicar, al todo estar dividido, esta capa contiene una logica casi nula
- Aprendimos a manejar las distintas excepciones personaliazadas que habiamos creado, la de validacion, la de no encontrada etc
- Esto lo hicimos mediante un **middleware** que su funcion es hacer lo que dije arriba mediante el mediador a traves de un switch
![middleware_excepciones](./imgs/middleware_excepciones.png)
- y solo debemos agregar el **middleware** a nuestra caja de dependecias
![middleware_dependencias](./imgs/middleware_excepciones_dependencias.png)
- Y conseguimos que nuestros controladores queden limpios y sin logica y asi evitamos repetir esos **try catch** de los controladores
![controladores](./imgs/controladores.png)
- fue un modulo muy sencillo. Con la arquitectura limpia podemos conseguir esta facilidad al llegar a nuestra presentacion

---

## 🚀 Desarrollando Casos de Uso

- Vamos a terminar los casos de uso que estabamos construyendo en nuestra capa de **Aplicacion**


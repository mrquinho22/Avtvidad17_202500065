# Reporte de Laboratorio: Arquitectura Multi-Nivel (N-Tier) y Patrón MVC en .NET

## Parte 1: Fundamentación Teórica y Análisis Crítico

### 1. El tránsito hacia los sistemas distribuidos y multi-capa

#### La limitación del monolito local
Cuando la interfaz, la lógica de negocio y el almacenamiento de datos viven en una sola máquina física, el sistema depende por completo de ese equipo. Esto provoca varios problemas:

- La sincronización de datos con otros usuarios o sedes se vuelve difícil porque la información queda aislada localmente.
- La escalabilidad es muy limitada, ya que todo el procesamiento y almacenamiento recae en un solo equipo.
- Si la máquina falla, se detiene toda la aplicación.
- El mantenimiento y las actualizaciones son más riesgosos porque cualquier cambio afecta al sistema completo.

En un sistema moderno, los componentes se distribuyen para que cada uno cumpla una función específica y pueda crecer sin comprometer a los demás.

#### Distinción crítica: Layers vs. Tiers
Las **capas lógicas** (`layers`) representan la organización interna del software según sus responsabilidades. Por ejemplo, una capa de presentación, una capa de negocio y una capa de datos. Son una separación conceptual del código.

Los **niveles físicos** (`tiers`) representan dónde se ejecutan realmente esos componentes, es decir, la distribución en infraestructura o hardware. Por ejemplo, un servidor web, un servidor de aplicaciones y un servidor de base de datos.

En resumen:

- `Layers`: separación lógica del código.
- `Tiers`: separación física del despliegue.

Se puede tener una aplicación con varias capas lógicas ejecutándose en un solo servidor físico, o bien distribuirlas en distintos equipos según las necesidades del sistema.

#### Responsabilidades en la arquitectura de 3 niveles

**Nivel 1: Capa de Presentación (Presentation Tier)**

- Su misión es interactuar con el usuario.
- Captura datos de entrada y muestra resultados de salida.
- No debe contener reglas complejas del negocio ni acceso directo a la base de datos.
- Tecnologías comunes: navegador web, HTML, CSS, JavaScript, Razor Views.

**Nivel 2: Capa de Aplicación o Negocio (Application Tier)**

- Su misión es aplicar las reglas del sistema.
- Valida datos, coordina procesos y decide cómo responder a las solicitudes.
- Actúa como intermediario entre la interfaz y la persistencia.
- Tecnologías comunes: ASP.NET Core, C#, servicios, controladores y lógica de dominio.

**Nivel 3: Capa de Datos (Data Tier)**

- Su misión es almacenar, consultar y proteger la información.
- Debe encargarse de la persistencia y recuperación de datos.
- No debe exponer sus estructuras internas directamente al usuario final.
- Tecnologías comunes: SQL Server, PostgreSQL, MySQL, SQLite, ORMs como Entity Framework.

#### Seguridad perimetral
Exponer públicamente el puerto de una base de datos a internet es un error crítico porque amplía innecesariamente la superficie de ataque. Un atacante podría intentar:

- Fuerza bruta de credenciales.
- Explotación de vulnerabilidades del motor de base de datos.
- Robo, alteración o destrucción de información.
- Reconocimiento de estructura interna del sistema.

La buena práctica es que la base de datos permanezca en una red interna o privada y solo sea accesible desde la capa de aplicación. De esa forma, el cliente nunca se comunica directamente con la base de datos; siempre pasa por el servidor de aplicación, que valida y controla cada solicitud.

### 2. Desacoplamiento lógico con el patrón MVC

#### La crisis del código espagueti
Mezclar sentencias SQL, lógica matemática y etiquetas visuales en un mismo archivo produce un sistema difícil de mantener porque:

- Cada cambio impacta varias responsabilidades al mismo tiempo.
- El código pierde legibilidad y se vuelve más propenso a errores.
- Las pruebas unitarias se complican, ya que no se puede aislar fácilmente la lógica.
- La reutilización disminuye porque los componentes dependen demasiado entre sí.
- El mantenimiento correctivo y evolutivo se vuelve lento y costoso.

Ese tipo de mezcla rompe el principio de separación de responsabilidades y conduce a un alto acoplamiento.

#### Separación de preocupaciones (SoC)

**Modelo**

El modelo representa los datos y, según el diseño de la aplicación, también las reglas del dominio relacionadas con esos datos. No debe conocer cómo se muestran los datos en pantalla porque su responsabilidad no es la presentación, sino representar el estado y estructura de la información.

**Vista**

La vista se considera una entidad pasiva porque su trabajo principal es mostrar información al usuario. Es "inteligente" solo en el sentido de que sabe cómo renderizar datos, pero no debe tomar decisiones de negocio. Tiene estrictamente prohibido contener:

- Consultas SQL.
- Reglas de negocio complejas.
- Cálculos centrales del sistema.
- Acceso directo a infraestructura de persistencia.

**Controlador**

El controlador actúa como intermediario táctico. Recibe la petición HTTP, interpreta los parámetros de entrada, coordina la llamada al modelo o a la lógica de negocio y selecciona la vista adecuada para responder. En otras palabras, funciona como director de orquesta porque conecta los componentes sin asumir las responsabilidades de todos ellos.

#### Métricas de ingeniería de software
El patrón MVC ayuda a lograr **alta cohesión** porque cada componente se concentra en una responsabilidad bien definida:

- El modelo maneja datos y dominio.
- La vista renderiza la interfaz.
- El controlador coordina la interacción.

También promueve **bajo acoplamiento** porque esos componentes se relacionan mediante contratos claros y no dependen de detalles internos innecesarios. Esto favorece:

- Mayor mantenibilidad.
- Mejor escalabilidad.
- Pruebas unitarias más simples.
- Sustitución o modificación de componentes con menos riesgo.

En un entorno profesional, alta cohesión y bajo acoplamiento son señales de una arquitectura sana y sostenible.

## Parte 2: Modelado del Ciclo de Vida y Enrutamiento Semántico

### 1. Mapeo analítico de URLs

Plantilla base de ASP.NET Core MVC:

`{controller=Home}/{action=Index}/{id?}`

| URL entrante del cliente | Clase controladora buscada por el framework | Método (acción) ejecutado | Parámetro `id` inyectado |
|---|---|---|---|
| `https://ingenieria.usac.edu.gt/ControlAcademico/Login` | `ControlAcademicoController` | `Login` | Ninguno / opcional |
| `https://ingenieria.usac.edu.gt/Estudiante/Historial/20260123` | `EstudianteController` | `Historial` | `20260123` |
| `https://ingenieria.usac.edu.gt/Asignacion/Detalle/10` | `AsignacionController` | `Detalle` | `10` |
| `https://ingenieria.usac.edu.gt/Home` | `HomeController` | `Index` | Ninguno / opcional |

### 2. Diagramación del flujo interactivo

1. El usuario hace clic en un botón o enlace dentro del navegador y el cliente genera una petición HTTP hacia una URL del sistema.
2. La petición llega al servidor web de ASP.NET Core y el motor de enrutamiento analiza la URL para decidir qué controlador y qué acción deben atenderla.
3. El **Controlador** recibe la solicitud, extrae parámetros de entrada y coordina la operación correspondiente.
4. El controlador consulta o utiliza el **Modelo** para obtener, validar o preparar los datos necesarios para la respuesta.
5. Con esos datos, el controlador selecciona una **Vista**, la vista renderiza HTML dinámico y el servidor devuelve ese resultado al navegador para que el usuario vea la página final.

## Parte 5: Referencias bibliográficas

1. Facultad de Ingeniería, USAC. (2026). *Sesión 11: Modelado Base y Arquitecturas de Despliegue. Evolución de Sistemas Distribuidos, Fundamentos del Modelo Cliente-Servidor y Diseño Físico Multi-Capas (N-Tier).* Laboratorio del curso Introducción a la Programación y Computación 2. Guatemala.
2. Facultad de Ingeniería, USAC. (2026). *Sesión 12: Arquitectura y Componentes del Patrón MVC. Desacoplamiento Lógico de Software, Ciclo de Vida de las Peticiones y Enrutamiento en Aplicaciones Interactivas Modernas.* Laboratorio del curso Introducción a la Programación y Computación 2. Guatemala.
3. Microsoft. (2026). *ASP.NET Core MVC overview.* https://learn.microsoft.com/aspnet/core/mvc/overview
4. Microsoft. (2026). *Routing in ASP.NET Core.* https://learn.microsoft.com/aspnet/core/fundamentals/routing

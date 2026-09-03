# Predictor de Consumo del Hogar

Aplicación web ASP.NET Core MVC para analizar el consumo eléctrico mensual de un hogar y estimar su comportamiento del siguiente período. El usuario introduce el historial de los últimos 12 meses, selecciona un modo de predicción y consulta los resultados calculados.

## Funcionalidades

- **Promedio Móvil Simple (SMA):** calcula el promedio de los últimos tres registros y lo utiliza como estimación del siguiente mes.
- **Regresión Lineal:** calcula la tendencia lineal del historial, estima el consumo del mes 13 y muestra la pendiente en kWh por mes.
- **Variación Porcentual:** calcula la variación entre meses consecutivos, el promedio de las variaciones válidas y una descripción de la tendencia general.
- **Detección de Tendencia:** cuenta cuántos meses subieron, bajaron o permanecieron estables y determina la tendencia predominante.

## Requisitos

- .NET SDK 10.0 o una versión compatible con `net10.0`.
- Un navegador web.

## Instalación y ejecución

Desde la raíz del repositorio, ejecuta:

```bash
dotnet restore
dotnet build
dotnet run --project WebApp/WebApp.csproj
```

La aplicación estará disponible en:

- HTTPS: `https://localhost:7295`
- HTTP: `http://localhost:5019`

Si el navegador muestra una advertencia para el certificado HTTPS local, puedes utilizar la dirección HTTP o confiar en el certificado de desarrollo de .NET.

## Cómo usar la aplicación

1. Abre la aplicación en el navegador.
2. Visita **Modos** o abre directamente `/Modos`.
3. Selecciona el método de predicción y pulsa **Guardar**.
4. Regresa a la página principal en `/Home` o `/`.
5. Introduce exactamente 12 registros, uno por línea, con el formato `YYYY-MM-DD, valor`.
6. Pulsa **Calcular Predicción** para ver el resultado del modo seleccionado.

Ejemplo de entrada:

```text
2025-01-01, 320
2025-02-01, 310
2025-03-01, 335
2025-04-01, 342
2025-05-01, 350
2025-06-01, 347
2025-07-01, 360
2025-08-01, 372
2025-09-01, 365
2025-10-01, 380
2025-11-01, 391
2025-12-01, 400
```

### Reglas de validación

- Deben enviarse exactamente 12 líneas no vacías.
- Cada línea debe contener una fecha y un valor separados por una coma.
- La fecha debe ser válida.
- El consumo debe ser un número válido y no puede ser negativo.
- En la variación porcentual, la primera fila no tiene variación y una fila cuyo consumo anterior sea cero tampoco se puede calcular.

## Estructura del proyecto

```text
BusinessLogic/
	DTOs/          Modelos de datos para entradas y resultados
	Enums/         Modos de predicción disponibles
	Helpers/       Utilidades para nombres visibles
	Services/      Algoritmos de cálculo y selección de modo
	ViewModels/    Modelos usados por las vistas MVC
WebApp/
	Controllers/   Endpoints Home y Modos
	Views/         Vistas Razor de la aplicación
	wwwroot/       CSS y recursos estáticos
```

El modo seleccionado se guarda en memoria mediante un servicio singleton y se restablece al reiniciar la aplicación. El proyecto no utiliza una base de datos.

## Licencia

Este proyecto está bajo la Licencia MIT. Consulta el archivo [LICENSE](LICENSE) para más detalles.
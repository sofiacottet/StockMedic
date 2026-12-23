# 🏥 StockMedic - Sistema de Gestión de Insumos

Proyecto académico desarrollado en C# con Windows Forms y SQL Server, organizado en capas.

## 📌 Descripción

Aplicación de escritorio para registrar el ingreso de insumos, indicando la empresa fabricante, la cantidad y la persona responsable.

El sistema permite:

- Agregar varios ingresos a una lista y guardarlos todos juntos
- Validar los datos antes de agregarlos
- Listar los ingresos registrados, con el nombre de su empresa
- Modificar la cantidad de un ingreso
- Eliminar un ingreso, con confirmación previa

<img width="1020" height="636" alt="image" src="https://github.com/user-attachments/assets/a23038b2-1a06-41fd-8912-eb1f372cc0ff" />

## ✅ Validaciones

- Código de barras de 6 caracteres alfanuméricos
- Nombre del insumo de más de 3 caracteres
- Descripción de más de 5 caracteres
- Empresa fabricante existente en la base de datos
- Cantidad mayor a cero
- Nombre del responsable de más de 4 caracteres

## 🏗 Arquitectura en capas

| Capa | Responsabilidad |
|---|---|
| StockMedic | Interfaz con el usuario (Windows Forms) |
| BLL | Reglas de negocio y transacciones |
| DAL | Acceso a la base de datos |
| Mapper | Conversión de filas en objetos |
| Entity | Clases Empresa e Ingreso |

## 🧠 Conceptos aplicados

- Programación Orientada a Objetos
- Transacciones con TransactionScope: se guarda todo o nada
- Consultas parametrizadas
- Consultas con INNER JOIN
- Manejo de excepciones

## 💻 Tecnologías utilizadas

- C# / .NET 10
- Windows Forms
- SQL Server
- ADO.NET (Microsoft.Data.SqlClient)

## 🚀 Cómo ejecutarlo

1. Tener instalados .NET 10 SDK, Visual Studio y SQL Server Express.
2. Ejecutar `StockMedic.sql` en SQL Server Management Studio.
3. Si la instancia no es `localhost\SQLEXPRESS`, editar `StockMedic/appsettings.json`.
4. Abrir `StockMedic.slnx` y presionar F5.

## 👩‍💻 Autora

Sofía Juliana Serena Cottet  
Estudiante de Analista Programador

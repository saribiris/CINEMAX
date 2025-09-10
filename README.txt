CINEMAX - Complete project
--------------------------
1) Abrir CINEMAX.sln en Visual Studio 2022 o superior.
2) Modificar appsettings.json -> DefaultConnection -> Server=TU_SERVIDOR
3) Restaurar paquetes (dotnet restore / Administrar NuGet)
4) En la Consola del Administrador de Paquetes (Default project: CINEMAX):
   Add-Migration InitialCreate
   Update-Database
5) Ejecutar (F5 o dotnet run).

Notas:
- Ranking requiere login (Identity).
- Puedes agregar/editar/eliminar películas desde la interfaz.
- Seed inicial agrega varias películas.

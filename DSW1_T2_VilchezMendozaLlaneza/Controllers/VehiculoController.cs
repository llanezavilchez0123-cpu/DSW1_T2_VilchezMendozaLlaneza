using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using DSW1_T2_VilchezMendozaLlaneza.Models;

namespace DSW1_T2_VilchezMendozaLlaneza.Controllers;

public class VehiculoController : Controller
{
    private readonly IConfiguration _configuration;

    public VehiculoController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // LISTAR VEHICULOS
    IEnumerable<Vehiculo> ListarVehiculos()
    {
        List<Vehiculo> listaVehiculos = new List<Vehiculo>();

        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_ListarVehiculos", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            while (sqlDataReader.Read())
            {
                listaVehiculos.Add(new Vehiculo()
                {
                    Id = sqlDataReader.GetInt32(0),
                    Placa = sqlDataReader.GetString(1),
                    Marca = sqlDataReader.GetString(2),
                    Modelo = sqlDataReader.GetString(3),
                    Anio = sqlDataReader.GetInt32(4),
                    Precio = sqlDataReader.GetDecimal(5),
                    Estado = sqlDataReader.GetString(6)
                });
            }

            sqlDataReader.Close();
        }

        return listaVehiculos;
    }

    // OBTENER VEHICULO POR ID
    Vehiculo? ObtenerVehiculo(int id)
    {
        Vehiculo? vehiculo = null;

        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_ObtenerVehiculo", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@Id", id);

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            if (sqlDataReader.Read())
            {
                vehiculo = new Vehiculo()
                {
                    Id = sqlDataReader.GetInt32(0),
                    Placa = sqlDataReader.GetString(1),
                    Marca = sqlDataReader.GetString(2),
                    Modelo = sqlDataReader.GetString(3),
                    Anio = sqlDataReader.GetInt32(4),
                    Precio = sqlDataReader.GetDecimal(5),
                    Estado = sqlDataReader.GetString(6)
                };
            }

            sqlDataReader.Close();
        }

        return vehiculo;
    }

    // REGISTRAR VEHICULO
    string RegistrarVehiculo(Vehiculo vehiculo)
    {
        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_RegistrarVehiculo", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;

            sqlCommand.Parameters.AddWithValue("@Placa", vehiculo.Placa);
            sqlCommand.Parameters.AddWithValue("@Marca", vehiculo.Marca);
            sqlCommand.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
            sqlCommand.Parameters.AddWithValue("@Anio", vehiculo.Anio);
            sqlCommand.Parameters.AddWithValue("@Precio", vehiculo.Precio);
            sqlCommand.Parameters.AddWithValue("@Estado", vehiculo.Estado);

            int cantidadFilas = sqlCommand.ExecuteNonQuery();

            return cantidadFilas > 0
                ? "Vehículo registrado correctamente."
                : "No se pudo registrar el vehículo.";
        }
    }

    // ACTUALIZAR VEHICULO
    string ActualizarVehiculo(Vehiculo vehiculo)
    {
        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_ActualizarVehiculo", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;

            sqlCommand.Parameters.AddWithValue("@Id", vehiculo.Id);
            sqlCommand.Parameters.AddWithValue("@Placa", vehiculo.Placa);
            sqlCommand.Parameters.AddWithValue("@Marca", vehiculo.Marca);
            sqlCommand.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
            sqlCommand.Parameters.AddWithValue("@Anio", vehiculo.Anio);
            sqlCommand.Parameters.AddWithValue("@Precio", vehiculo.Precio);
            sqlCommand.Parameters.AddWithValue("@Estado", vehiculo.Estado);

            int cantidadFilas = sqlCommand.ExecuteNonQuery();

            return cantidadFilas > 0
                ? "Vehículo actualizado correctamente."
                : "No se pudo actualizar el vehículo.";
        }
    }

    // ELIMINAR VEHICULO
    string EliminarVehiculo(int id)
    {
        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_EliminarVehiculo", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@Id", id);

            int cantidadFilas = sqlCommand.ExecuteNonQuery();

            return cantidadFilas > 0
                ? "Vehículo eliminado correctamente."
                : "No se encontró el vehículo.";
        }
    }

    // ACCIONES MVC

    [HttpGet]
    public IActionResult Index(int pagina = 0)
    {
        List<Vehiculo> vehiculos = ListarVehiculos()
            .OrderBy(v => v.Id)
            .ToList();

        // INDICADORES DEL DASHBOARD
        ViewBag.TotalVehiculos = vehiculos.Count;

        ViewBag.Disponibles = vehiculos.Count(
            v => v.Estado == "Disponible");

        ViewBag.Reservados = vehiculos.Count(
            v => v.Estado == "Reservado");

        ViewBag.Mantenimiento = vehiculos.Count(
            v => v.Estado == "Mantenimiento");

        // PAGINACION
        int cantidadItems = 5;

        int cantidadElementos = vehiculos.Count;

        int cantidadPaginas = cantidadElementos % cantidadItems == 0
            ? cantidadElementos / cantidadItems
            : cantidadElementos / cantidadItems + 1;

        pagina = Math.Clamp(pagina, 0,
            Math.Max(0, cantidadPaginas - 1));

        ViewBag.paginaActual = pagina;
        ViewBag.cantidadPaginas = cantidadPaginas;
        ViewBag.cantidadElementos = cantidadElementos;

        return View(vehiculos
            .Skip(cantidadItems * pagina)
            .Take(cantidadItems));
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }

        TempData["Mensaje"] = RegistrarVehiculo(vehiculo);

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        Vehiculo? vehiculo = ObtenerVehiculo(id);

        if (vehiculo == null)
        {
            return NotFound();
        }

        return View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(Vehiculo vehiculo)
    {
        if (vehiculo.Id <= 0 ||
            ObtenerVehiculo(vehiculo.Id) == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }

        TempData["Mensaje"] = ActualizarVehiculo(vehiculo);

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        if (ObtenerVehiculo(id) == null)
        {
            return NotFound();
        }

        try
        {
            TempData["Mensaje"] = EliminarVehiculo(id);
        }
        catch (SqlException)
        {
            TempData["Mensaje"] =
                "No se pudo eliminar el vehículo.";
        }

        return RedirectToAction("Index");
    }
    // BUSCAR VEHICULOS POR MARCA Y MODELO
    IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo)
    {
        List<Vehiculo> listaVehiculos = new List<Vehiculo>();

        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_BuscarVehiculos", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;

            sqlCommand.Parameters.AddWithValue("@Marca", marca);
            sqlCommand.Parameters.AddWithValue("@Modelo", modelo);

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            while (sqlDataReader.Read())
            {
                listaVehiculos.Add(new Vehiculo()
                {
                    Id = sqlDataReader.GetInt32(0),
                    Placa = sqlDataReader.GetString(1),
                    Marca = sqlDataReader.GetString(2),
                    Modelo = sqlDataReader.GetString(3),
                    Anio = sqlDataReader.GetInt32(4),
                    Precio = sqlDataReader.GetDecimal(5),
                    Estado = sqlDataReader.GetString(6)
                });
            }

            sqlDataReader.Close();
        }

        return listaVehiculos;
    }

    // RESERVAR VEHICULO
    string ReservarVehiculo(int id)
    {
        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_ReservarVehiculo", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;

            sqlCommand.Parameters.AddWithValue("@Id", id);

            int cantidadFilas = sqlCommand.ExecuteNonQuery();

            return cantidadFilas > 0
                ? "Vehículo reservado correctamente."
                : "El vehículo no se encuentra disponible.";
        }
    }

    // FINALIZAR RESERVA
    string FinalizarReservaVehiculo(int id)
    {
        using (SqlConnection sqlConnection = new SqlConnection(
            _configuration["ConnectionStrings:DefaultConnection"]))
        {
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand(
                "usp_FinalizarReserva", sqlConnection);

            sqlCommand.CommandType = CommandType.StoredProcedure;

            sqlCommand.Parameters.AddWithValue("@Id", id);

            int cantidadFilas = sqlCommand.ExecuteNonQuery();

            return cantidadFilas > 0
                ? "Reserva finalizada correctamente."
                : "El vehículo no tiene una reserva activa.";
        }
    }

    // ACCION BUSCAR
    [HttpGet]
    public IActionResult Buscar(
        string marca = "", string modelo = "", int pagina = 0)
    {
        IEnumerable<Vehiculo> vehiculos = BuscarVehiculos(
            marca ?? "", modelo ?? "")
            .OrderBy(v => v.Id);

        int cantidadItems = 5;
        int cantidadElementos = vehiculos.Count();

        int cantidadPaginas = cantidadElementos % cantidadItems == 0
            ? cantidadElementos / cantidadItems
            : cantidadElementos / cantidadItems + 1;

        pagina = Math.Clamp(pagina, 0,
            Math.Max(0, cantidadPaginas - 1));

        ViewBag.Marca = marca;
        ViewBag.Modelo = modelo;
        ViewBag.paginaActual = pagina;
        ViewBag.cantidadPaginas = cantidadPaginas;
        ViewBag.cantidadElementos = cantidadElementos;

        return View(vehiculos
            .Skip(cantidadItems * pagina)
            .Take(cantidadItems));
    }

    // ACCION DETALLE
    [HttpGet]
    public IActionResult Detalle(int id)
    {
        Vehiculo? vehiculo = ObtenerVehiculo(id);

        if (vehiculo == null)
        {
            return NotFound();
        }

        return View(vehiculo);
    }

    // ACCION RESERVAR
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reservar(int id)
    {
        Vehiculo? vehiculo = ObtenerVehiculo(id);

        if (vehiculo == null)
        {
            return NotFound();
        }

        if (vehiculo.Estado != "Disponible")
        {
            TempData["Mensaje"] =
                "El vehículo no se encuentra disponible.";

            return RedirectToAction("Detalle", new { id = id });
        }

        TempData["Mensaje"] = ReservarVehiculo(id);

        return RedirectToAction("Detalle", new { id = id });
    }

    // ACCION FINALIZAR RESERVA
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult FinalizarReserva(int id)
    {
        Vehiculo? vehiculo = ObtenerVehiculo(id);

        if (vehiculo == null)
        {
            return NotFound();
        }

        if (vehiculo.Estado != "Reservado")
        {
            TempData["Mensaje"] =
                "El vehículo no tiene una reserva activa.";

            return RedirectToAction("Detalle", new { id = id });
        }

        TempData["Mensaje"] = FinalizarReservaVehiculo(id);

        return RedirectToAction("Detalle", new { id = id });
    }
    [HttpGet]
    public IActionResult Inicio()
    {
        List<Vehiculo> vehiculos = ListarVehiculos().ToList();

        ViewBag.TotalVehiculos = vehiculos.Count;

        ViewBag.Disponibles = vehiculos.Count(
            v => v.Estado == "Disponible");

        ViewBag.Reservados = vehiculos.Count(
            v => v.Estado == "Reservado");

        ViewBag.Mantenimiento = vehiculos.Count(
            v => v.Estado == "Mantenimiento");

        return View();
    }
}
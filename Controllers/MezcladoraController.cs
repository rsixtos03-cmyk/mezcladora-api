using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace MezcladoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MezcladoraController : ControllerBase
    {
        private string connectionString = "Data Source=mezcladora.db";

        public MezcladoraController()
        {
            CrearTablaSiNoExiste();
            AgregarColumnaTipoProceso();  // ⬅️ NUEVA LÍNEA AGREGADA
        }

        private void CrearTablaSiNoExiste()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS ProcesoMezcladora (
                            ID INTEGER PRIMARY KEY AUTOINCREMENT,
                            Fecha TEXT NOT NULL,
                            Hora TEXT NOT NULL,
                            MezcladoraID INTEGER NOT NULL,
                            Olla TEXT NOT NULL,
                            NumeroOperacion INTEGER NOT NULL,
                            TipoProceso TEXT NOT NULL DEFAULT 'Acrilastic',  -- ⬅️ NUEVA COLUMNA AGREGADA
                            RPM_Aspas_Set REAL,
                            RPM_Aspas_Real REAL,
                            RPM_Disco_Set REAL,
                            RPM_Disco_Real REAL,
                            Flujo_Agua_Entrada REAL,
                            Flujo_Agua_Salida REAL,
                            Temp_Entrada_Flujo REAL,
                            Temp_Salida_Flujo REAL,
                            Vacio REAL,
                            Temp_Mezcla REAL
                        )";
                    command.ExecuteNonQuery();
                    Console.WriteLine("✅ Tabla de base de datos creada/verificada");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error creando tabla: {ex.Message}");
            }
        }

        // ⬇️⬇️⬇️ NUEVO MÉTODO AGREGADO ⬇️⬇️⬇️
        private void AgregarColumnaTipoProceso()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // Verificar si la columna ya existe
                    var checkCommand = connection.CreateCommand();
                    checkCommand.CommandText = @"
                        SELECT COUNT(*) FROM pragma_table_info('ProcesoMezcladora') 
                        WHERE name = 'TipoProceso'";
                    
                    var existe = Convert.ToInt32(checkCommand.ExecuteScalar()) > 0;
                    
                    if (!existe)
                    {
                        // Agregar la columna si no existe
                        var alterCommand = connection.CreateCommand();
                        alterCommand.CommandText = @"
                            ALTER TABLE ProcesoMezcladora 
                            ADD COLUMN TipoProceso TEXT NOT NULL DEFAULT 'Acrilastic'";
                        alterCommand.ExecuteNonQuery();
                        Console.WriteLine("✅ Columna TipoProceso agregada a la tabla existente");
                    }
                    else
                    {
                        Console.WriteLine("ℹ️ Columna TipoProceso ya existe en la tabla");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error agregando columna TipoProceso: {ex.Message}");
            }
        }

        [HttpPost("guardar")]
        public IActionResult GuardarDatos([FromBody] DatosMezcladora datos)
        {
            try
            {
                // Validar datos requeridos
                if (string.IsNullOrEmpty(datos.Olla) || datos.MezcladoraID == 0)
                {
                    return BadRequest(new { error = "MezcladoraID y Olla son requeridos" });
                }

                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        INSERT INTO ProcesoMezcladora 
                        (Fecha, Hora, MezcladoraID, Olla, NumeroOperacion, TipoProceso,  -- ⬅️ AGREGADO TipoProceso
                         RPM_Aspas_Set, RPM_Aspas_Real, RPM_Disco_Set, RPM_Disco_Real,
                         Flujo_Agua_Entrada, Flujo_Agua_Salida, 
                         Temp_Entrada_Flujo, Temp_Salida_Flujo, 
                         Vacio, Temp_Mezcla) 
                        VALUES 
                        (@Fecha, @Hora, @MezcladoraID, @Olla, @NumeroOperacion, @TipoProceso,  -- ⬅️ AGREGADO @TipoProceso
                         @RPM_Aspas_Set, @RPM_Aspas_Real, @RPM_Disco_Set, @RPM_Disco_Real,
                         @Flujo_Agua_Entrada, @Flujo_Agua_Salida,
                         @Temp_Entrada_Flujo, @Temp_Salida_Flujo,
                         @Vacio, @Temp_Mezcla)";
                    
                    // Parámetros
                    command.Parameters.AddWithValue("@Fecha", datos.Fecha ?? DateTime.Now.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@Hora", datos.Hora ?? DateTime.Now.ToString("HH:mm:ss"));
                    command.Parameters.AddWithValue("@MezcladoraID", datos.MezcladoraID);
                    command.Parameters.AddWithValue("@Olla", datos.Olla);
                    command.Parameters.AddWithValue("@NumeroOperacion", datos.NumeroOperacion);
                    command.Parameters.AddWithValue("@TipoProceso", datos.TipoProceso ?? "Acrilastic");  // ⬅️ NUEVO PARÁMETRO
                    command.Parameters.AddWithValue("@RPM_Aspas_Set", datos.RPM_Aspas_Set);
                    command.Parameters.AddWithValue("@RPM_Aspas_Real", datos.RPM_Aspas_Real);
                    command.Parameters.AddWithValue("@RPM_Disco_Set", datos.RPM_Disco_Set);
                    command.Parameters.AddWithValue("@RPM_Disco_Real", datos.RPM_Disco_Real);
                    command.Parameters.AddWithValue("@Flujo_Agua_Entrada", datos.Flujo_Agua_Entrada);
                    command.Parameters.AddWithValue("@Flujo_Agua_Salida", datos.Flujo_Agua_Salida);
                    command.Parameters.AddWithValue("@Temp_Entrada_Flujo", datos.Temp_Entrada_Flujo);
                    command.Parameters.AddWithValue("@Temp_Salida_Flujo", datos.Temp_Salida_Flujo);
                    command.Parameters.AddWithValue("@Vacio", datos.Vacio);
                    command.Parameters.AddWithValue("@Temp_Mezcla", datos.Temp_Mezcla);
                    
                    command.ExecuteNonQuery();
                }
                
                return Ok(new { 
                    mensaje = "✅ Datos guardados correctamente desde móvil",
                    tipoProceso = datos.TipoProceso ?? "Acrilastic"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        
       [HttpGet("registros")]
public IActionResult ObtenerRegistros()
{
    try
    {
        var registros = new List<object>();
        
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            
            var command = connection.CreateCommand();
            
            // ✅ CONSULTA CORREGIDA - SIN LIMIT y con nombres consistentes
            command.CommandText = @"
                SELECT 
                    ID,
                    Fecha,
                    Hora,
                    MezcladoraID,
                    Olla,
                    NumeroOperacion,
                    CAST(TipoProceso AS TEXT) as TipoProceso,
                    RPM_Aspas_Set as rpm_Aspas_Set,           -- ⬅️ ALIAS para frontend
                    RPM_Aspas_Real as rpm_Aspas_Real,         -- ⬅️ ALIAS para frontend
                    RPM_Disco_Set as rpm_Disco_Set,           -- ⬅️ ALIAS para frontend
                    RPM_Disco_Real as rpm_Disco_Real,         -- ⬅️ ALIAS para frontend
                    Flujo_Agua_Entrada as flujo_Agua_Entrada, -- ⬅️ ALIAS para frontend
                    Flujo_Agua_Salida as flujo_Agua_Salida,   -- ⬅️ ALIAS para frontend
                    Temp_Entrada_Flujo as temp_Entrada_Flujo, -- ⬅️ ALIAS para frontend
                    Temp_Salida_Flujo as temp_Salida_Flujo,   -- ⬅️ ALIAS para frontend
                    Vacio as vacio,                           -- ⬅️ ALIAS para frontend
                    Temp_Mezcla as temp_Mezcla                -- ⬅️ ALIAS para frontend
                FROM ProcesoMezcladora 
                ORDER BY 
                    Fecha DESC,
                    Hora DESC,
                    MezcladoraID ASC";
            
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    registros.Add(new {
                        ID = reader.GetInt32(0),
                        Fecha = reader.GetString(1),
                        Hora = reader.GetString(2),
                        MezcladoraID = reader.GetInt32(3),
                        Olla = reader.GetString(4),
                        NumeroOperacion = reader.GetInt32(5),
                        TipoProceso = reader.IsDBNull(6) ? "Acrilastic" : reader.GetString(6),
                        // ✅ AHORA con nombres que coinciden con el frontend
                        rpm_Aspas_Set = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                        rpm_Aspas_Real = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8),
                        rpm_Disco_Set = reader.IsDBNull(9) ? 0 : reader.GetDecimal(9),
                        rpm_Disco_Real = reader.IsDBNull(10) ? 0 : reader.GetDecimal(10),
                        flujo_Agua_Entrada = reader.IsDBNull(11) ? 0 : reader.GetDecimal(11),
                        flujo_Agua_Salida = reader.IsDBNull(12) ? 0 : reader.GetDecimal(12),
                        temp_Entrada_Flujo = reader.IsDBNull(13) ? 0 : reader.GetDecimal(13),
                        temp_Salida_Flujo = reader.IsDBNull(14) ? 0 : reader.GetDecimal(14),
                        vacio = reader.IsDBNull(15) ? 0 : reader.GetDecimal(15),
                        temp_Mezcla = reader.IsDBNull(16) ? 0 : reader.GetDecimal(16)
                    });
                }
            }
        }
        
        Console.WriteLine($"📊 Total de registros enviados: {registros.Count}");
        
        // Debug: mostrar primeros registros
        if (registros.Count > 0)
        {
            var primerRegistro = registros[0];
            Console.WriteLine($"🔍 Primer registro - RPM Aspas Set: {primerRegistro.GetType().GetProperty("rpm_Aspas_Set")?.GetValue(primerRegistro)}");
            Console.WriteLine($"🔍 Primer registro - RPM Aspas Real: {primerRegistro.GetType().GetProperty("rpm_Aspas_Real")?.GetValue(primerRegistro)}");
        }
        
        return Ok(registros);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ ERROR en ObtenerRegistros: {ex.Message}");
        return BadRequest(new { error = ex.Message });
    }
}

        [HttpGet("registros-por-fecha")]
        public IActionResult ObtenerRegistrosPorFecha()
        {
            try
            {
                var registros = new List<object>();
                
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    var command = connection.CreateCommand();
                    // ✅ CONSULTA CORREGIDA - Columnas específicas con CAST
                    command.CommandText = @"
                        SELECT 
                            ID,
                            Fecha,
                            Hora,
                            MezcladoraID,
                            Olla,
                            NumeroOperacion,
                            CAST(TipoProceso AS TEXT) as TipoProceso,
                            RPM_Aspas_Real,
                            RPM_Disco_Real,
                            Temp_Mezcla
                        FROM ProcesoMezcladora 
                        ORDER BY Fecha DESC, Hora DESC, MezcladoraID ASC
                        LIMIT 50";
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            registros.Add(new {
                                ID = reader.GetInt32(0),
                                Fecha = reader.GetString(1),
                                Hora = reader.GetString(2),
                                MezcladoraID = reader.GetInt32(3),
                                Olla = reader.GetString(4),
                                NumeroOperacion = reader.GetInt32(5),
                                TipoProceso = reader.IsDBNull(6) ? "Acrilastic" : reader.GetString(6),  // ⬅️ MANEJO SEGURO
                                RPM_Aspas_Real = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                                RPM_Disco_Real = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8),
                                Temp_Mezcla = reader.IsDBNull(9) ? 0 : reader.GetDecimal(9)
                            });
                        }
                    }
                }
                
                return Ok(registros);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR en ObtenerRegistrosPorFecha: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("registros-por-mezcladora")]
        public IActionResult ObtenerRegistrosPorMezcladora()
        {
            try
            {
                var registros = new List<object>();
                
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    var command = connection.CreateCommand();
                    // ✅ CONSULTA CORREGIDA - Columnas específicas con CAST
                    command.CommandText = @"
                        SELECT 
                            ID,
                            Fecha,
                            Hora,
                            MezcladoraID,
                            Olla,
                            NumeroOperacion,
                            CAST(TipoProceso AS TEXT) as TipoProceso,
                            RPM_Aspas_Real,
                            RPM_Disco_Real,
                            Temp_Mezcla
                        FROM ProcesoMezcladora 
                        ORDER BY MezcladoraID ASC, Fecha DESC, Hora DESC
                        LIMIT 50";
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            registros.Add(new {
                                ID = reader.GetInt32(0),
                                Fecha = reader.GetString(1),
                                Hora = reader.GetString(2),
                                MezcladoraID = reader.GetInt32(3),
                                Olla = reader.GetString(4),
                                NumeroOperacion = reader.GetInt32(5),
                                TipoProceso = reader.IsDBNull(6) ? "Acrilastic" : reader.GetString(6),  // ⬅️ MANEJO SEGURO
                                RPM_Aspas_Real = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                                RPM_Disco_Real = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8),
                                Temp_Mezcla = reader.IsDBNull(9) ? 0 : reader.GetDecimal(9)
                            });
                        }
                    }
                }
                
                return Ok(registros);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR en ObtenerRegistrosPorMezcladora: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("registros-por-operacion")]
        public IActionResult ObtenerRegistrosPorOperacion()
        {
            try
            {
                var registros = new List<object>();
                
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    var command = connection.CreateCommand();
                    // ✅ CONSULTA CORREGIDA - Columnas específicas con CAST
                    command.CommandText = @"
                        SELECT 
                            ID,
                            Fecha,
                            Hora,
                            MezcladoraID,
                            Olla,
                            NumeroOperacion,
                            CAST(TipoProceso AS TEXT) as TipoProceso,
                            RPM_Aspas_Real,
                            RPM_Disco_Real,
                            Temp_Mezcla
                        FROM ProcesoMezcladora 
                        ORDER BY NumeroOperacion DESC, Fecha DESC, Hora DESC
                        LIMIT 50";
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            registros.Add(new {
                                ID = reader.GetInt32(0),
                                Fecha = reader.GetString(1),
                                Hora = reader.GetString(2),
                                MezcladoraID = reader.GetInt32(3),
                                Olla = reader.GetString(4),
                                NumeroOperacion = reader.GetInt32(5),
                                TipoProceso = reader.IsDBNull(6) ? "Acrilastic" : reader.GetString(6),  // ⬅️ MANEJO SEGURO
                                RPM_Aspas_Real = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                                RPM_Disco_Real = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8),
                                Temp_Mezcla = reader.IsDBNull(9) ? 0 : reader.GetDecimal(9)
                            });
                        }
                    }
                }
                
                return Ok(registros);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR en ObtenerRegistrosPorOperacion: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        // ⬇️⬇️⬇️ MÉTODO PARA REPARAR LA BASE DE DATOS SI ES NECESARIO ⬇️⬇️⬇️
        [HttpGet("reparar-bd")]
        public IActionResult RepararBaseDatos()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // Verificar la estructura actual de la tabla
                    var checkCommand = connection.CreateCommand();
                    checkCommand.CommandText = "PRAGMA table_info(ProcesoMezcladora)";
                    
                    Console.WriteLine("🔍 Estructura de la tabla ProcesoMezcladora:");
                    using (var reader = checkCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"Columna: {reader.GetString(1)}, Tipo: {reader.GetString(2)}");
                        }
                    }
                    
                    return Ok(new { mensaje = "✅ Verificación completada - Revisa la consola del servidor" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
    
    public class DatosMezcladora
    {
        public string? Fecha { get; set; }
        public string? Hora { get; set; }
        public int MezcladoraID { get; set; }
        public string? Olla { get; set; }
        public int NumeroOperacion { get; set; }
        public string? TipoProceso { get; set; }  // ⬅️ NUEVA PROPIEDAD AGREGADA
        public decimal RPM_Aspas_Set { get; set; }
        public decimal RPM_Aspas_Real { get; set; }
        public decimal RPM_Disco_Set { get; set; }
        public decimal RPM_Disco_Real { get; set; }
        public decimal Flujo_Agua_Entrada { get; set; }
        public decimal Flujo_Agua_Salida { get; set; }
        public decimal Temp_Entrada_Flujo { get; set; }
        public decimal Temp_Salida_Flujo { get; set; }
        public decimal Vacio { get; set; }
        public decimal Temp_Mezcla { get; set; }
    }
}
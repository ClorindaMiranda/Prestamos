using SQLite;
using PrestamosApp.Models;


namespace PrestamosApp.Data;

public class BaseDatosService
{
    private SQLiteAsyncConnection? _database;

    private async Task Init()
    {
        if (_database != null)
            return;

        // Ruta persistente segura para SQLite en MAUI
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "prestamos.db3");

        _database = new SQLiteAsyncConnection(databasePath);

        // Creamos las tablas si no existen
        await _database.CreateTableAsync<Cliente>();
        await _database.CreateTableAsync<Prestamo>();
        await _database.CreateTableAsync<Abono>();
    }

    public async Task<List<Cliente>> ObtenerClientesAsync()
    {
        await Init();
        return await _database.Table<Cliente>().ToListAsync();
    }

    public async Task<int> GuardarClienteAsync(Cliente cliente)
    {
        await Init();
        if (cliente.Id != 0)
        {
            return await _database.UpdateAsync(cliente);
        }
        else
        {
            return await _database.InsertAsync(cliente);
        }
    }

    public async Task<List<Prestamo>> ObtenerPrestamosAsync()
    {
        await Init();
        return await _database.Table<Prestamo>().ToListAsync();
    }

    public async Task<int> GuardarPrestamoAsync(Prestamo prestamo)
    {
        await Init();
        if (prestamo.Id != 0)
            return await _database.UpdateAsync(prestamo);
        else
            return await _database.InsertAsync(prestamo);
    }

    public async Task<List<Abono>> ObtenerAbonosPorPrestamoAsync(int prestamoId)
    {
        await Init();
        return await _database.Table<Abono>()
                              .Where(a => a.PrestamoId == prestamoId)
                              .ToListAsync();
    }

    public async Task<int> GuardarAbonoAsync(Abono abono)
    {
        await Init();
        return await _database.InsertAsync(abono);
    }

    public async Task<int> BorrarAbonoAsync(Abono abono)
    {
        await Init();
        return await _database!.DeleteAsync(abono);
    }
}
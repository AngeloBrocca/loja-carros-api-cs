using LojaCarrosApi.Data;
using LojaCarrosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LojaCarrosApi.Services
{
    public class CarroService
    {
        private readonly AppDbContext _context;

        public CarroService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Carro>> ListarTodos()
        {
            return await _context.Carros.ToListAsync();
        }

        public async Task<Carro?> BuscarPorId(string placa)
        {
            return await _context.Carros.FindAsync(placa);
        }

        public async Task<Carro> Salvar(Carro carro)
        {
            _context.Carros.Add(carro);
            await _context.SaveChangesAsync();

            return carro;
        }

        public async Task<Carro?> Atualizar(string placa, Carro carroAtualizado)
        {
            var carro = await _context.Carros.FindAsync(placa);

            if (carro == null)
                return null;

            carro.Marca = carroAtualizado.Marca;
            carro.Modelo = carroAtualizado.Modelo;
            carro.Ano = carroAtualizado.Ano;
            carro.Preco = carroAtualizado.Preco;
            carro.Cor = carroAtualizado.Cor;
            carro.Quilometragem = carroAtualizado.Quilometragem;

            await _context.SaveChangesAsync();

            return carro;
        }

        public async Task<bool> Deletar(string placa)
        {
            var carro = await _context.Carros.FindAsync(placa);

            if (carro == null)
                return false;

            _context.Carros.Remove(carro);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
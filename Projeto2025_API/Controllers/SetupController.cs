using Dominio.Entidades;
using InfraEstrutura.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace Projeto2025_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class SetupController : ControllerBase
    {
        private readonly EmpresaContexto _context;

        public SetupController(EmpresaContexto context)
        {
            _context = context;
        }

        /// <summary>
        /// Cria usuário administrador inicial (apenas para setup)
        /// </summary>
        [HttpPost("criar-admin")]
        public async Task<IActionResult> CriarAdminAsync()
        {
            try
            {
                // Verificar se já existe um admin
                var adminExistente = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.UserName == "ana" || u.Role == "Admin");
                
                if (adminExistente != null)
                {
                    return Ok(new { 
                        message = "Usuário administrador já existe!",
                        usuario = new {
                            id = adminExistente.Id,
                            nome = adminExistente.Nome,
                            email = adminExistente.Email,
                            userName = adminExistente.UserName,
                            role = adminExistente.Role,
                            ativo = adminExistente.Ativo
                        }
                    });
                }

                // Criar usuário administrador
                var admin = new Usuario
                {
                    Nome = "Administrador",
                    Email = "admin@sistema.com",
                    UserName = "ana",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword("123456", BCrypt.Net.BCrypt.GenerateSalt(12)),
                    Role = "Admin",
                    Ativo = true,
                    DataCriacao = DateTime.Now
                };
                
                _context.Usuarios.Add(admin);
                await _context.SaveChangesAsync();
                
                return Ok(new { 
                    message = "Usuário administrador criado com sucesso!",
                    usuario = new {
                        id = admin.Id,
                        nome = admin.Nome,
                        email = admin.Email,
                        userName = admin.UserName,
                        role = admin.Role,
                        ativo = admin.Ativo
                    },
                    credenciais = new {
                        username = "ana",
                        senha = "123456"
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar usuário administrador", error = ex.Message });
            }
        }

        /// <summary>
        /// Lista todos os usuários (para verificação)
        /// </summary>
        [HttpGet("usuarios")]
        public async Task<IActionResult> ListarUsuariosAsync()
        {
            try
            {
                var usuarios = await _context.Usuarios
                    .Select(u => new {
                        id = u.Id,
                        nome = u.Nome,
                        email = u.Email,
                        userName = u.UserName,
                        role = u.Role,
                        ativo = u.Ativo,
                        dataCriacao = u.DataCriacao
                    })
                    .ToListAsync();

                return Ok(new { 
                    message = "Usuários encontrados",
                    total = usuarios.Count,
                    usuarios = usuarios
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao listar usuários", error = ex.Message });
            }
        }
    }
}

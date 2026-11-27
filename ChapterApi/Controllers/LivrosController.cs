using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChapterApi.Interfaces;
using ChapterApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChapterApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _livroRepository;

        public LivrosController(ILivroRepository livroRepository)
        {
            _livroRepository = livroRepository;
        }

        /// <summary>
        /// Lista todos os livros cadastrados.
        /// </summary>
        /// <response code="200">Lista de livros.</response>
        /// <response code="500">Erro interno.</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<Livro>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Listar()
        {
            try
            {
                var livros = await _livroRepository.ListarAsync();
                return Ok(livros);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar livros." });
            }
        }

        /// <summary>
        /// Busca um livro pelo ID.
        /// </summary>
        /// <param name="id">ID do livro.</param>
        /// <response code="200">Livro encontrado.</response>
        /// <response code="404">Livro não encontrado.</response>
        /// <response code="500">Erro interno.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            try
            {
                var livro = await _livroRepository.BuscarPorIdAsync(id);
                if (livro == null)
                {
                    return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });
                }

                return Ok(livro);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar livro." });
            }
        }

        /// <summary>
        /// Cadastra um novo livro (requer autenticação JWT).
        /// </summary>
        /// <param name="novoLivro">Dados do livro.</param>
        /// <response code="201">Livro cadastrado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="500">Erro interno.</response>
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Cadastrar([FromBody] Livro novoLivro)
        {
            try
            {
                var livroCriado = await _livroRepository.CadastrarAsync(novoLivro);
                return CreatedAtAction(nameof(BuscarPorId), new { id = livroCriado.Id }, livroCriado);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro ao cadastrar livro." });
            }
        }

        /// <summary>
        /// Atualiza um livro existente (requer autenticação JWT).
        /// </summary>
        /// <param name="id">ID do livro.</param>
        /// <param name="livroAtualizado">Novos dados do livro.</param>
        /// <response code="200">Livro atualizado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="404">Livro não encontrado.</response>
        /// <response code="500">Erro interno.</response>
        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] Livro livroAtualizado)
        {
            try
            {
                var atualizado = await _livroRepository.AtualizarAsync(id, livroAtualizado);
                if (!atualizado)
                {
                    return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });
                }

                return Ok(new { mensagem = "Livro atualizado com sucesso." });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar livro." });
            }
        }

        /// <summary>
        /// Exclui um livro (requer autenticação JWT).
        /// </summary>
        /// <param name="id">ID do livro.</param>
        /// <response code="204">Livro excluído.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="404">Livro não encontrado.</response>
        /// <response code="500">Erro interno.</response>
        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                var deletado = await _livroRepository.DeletarAsync(id);
                if (!deletado)
                {
                    return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });
                }

                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro ao excluir livro." });
            }
        }
    }
}

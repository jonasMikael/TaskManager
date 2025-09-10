using Microsoft.AspNetCore.Mvc;
using TaskManager.CrossCutting.DTO;
using TaskManager.CrossCutting.Interfaces.Services;

namespace TaskManager.Api.Controllers
{
    /// <summary>
    /// Controller para gerenciamento de tarefas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        /// <summary>
        /// Construtor do TaskController
        /// </summary>
        /// <param name="taskService">Serviço de gerenciamento de tarefas</param>
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Cria uma nova tarefa
        /// </summary>
        /// <param name="request">Dados da tarefa a ser criada</param>
        /// <returns>Tarefa criada com sucesso</returns>
        /// <response code="201">Tarefa criada com sucesso</response>
        /// <response code="400">Dados inválidos fornecidos</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(TaskTO), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<TaskTO>> CreateTask([FromBody] CreateTaskRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var task = await _taskService.CreateTaskAsync(request);
                return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Lista todas as tarefas de um usuário específico
        /// </summary>
        /// <param name="userId">Identificador do usuário</param>
        /// <returns>Lista de tarefas do usuário</returns>
        /// <response code="200">Lista de tarefas retornada com sucesso</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("{userId}")]
        [ProducesResponseType(typeof(IEnumerable<TaskTO>), 200)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<TaskTO>>> GetUserTasks(string userId)
        {
            try
            {
                var tasks = await _taskService.GetTasksByUserIdAsync(userId);
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Busca uma tarefa específica pelo ID
        /// </summary>
        /// <param name="id">ID da tarefa</param>
        /// <returns>Detalhes da tarefa</returns>
        /// <response code="200">Tarefa encontrada com sucesso</response>
        /// <response code="404">Tarefa não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("task/{id}")]
        [ProducesResponseType(typeof(TaskTO), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<TaskTO>> GetTask(int id)
        {
            try
            {
                var task = await _taskService.GetTaskByIdAsync(id);
                if (task == null)
                    return NotFound($"Task with ID {id} not found");

                return Ok(task);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Marca uma tarefa como concluída
        /// </summary>
        /// <param name="id">ID da tarefa</param>
        /// <returns>Tarefa atualizada</returns>
        /// <response code="200">Tarefa marcada como concluída com sucesso</response>
        /// <response code="404">Tarefa não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPut("{id}/complete")]
        [ProducesResponseType(typeof(TaskTO), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<TaskTO>> CompleteTask(int id)
        {
            try
            {
                var task = await _taskService.CompleteTaskAsync(id);
                if (task == null)
                    return NotFound($"Task with ID {id} not found");

                return Ok(task);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Exclui uma tarefa
        /// </summary>
        /// <param name="id">ID da tarefa</param>
        /// <returns>Status de sucesso</returns>
        /// <response code="204">Tarefa excluída com sucesso</response>
        /// <response code="404">Tarefa não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult> DeleteTask(int id)
        {
            try
            {
                var result = await _taskService.DeleteTaskAsync(id);
                if (!result)
                    return NotFound($"Task with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}

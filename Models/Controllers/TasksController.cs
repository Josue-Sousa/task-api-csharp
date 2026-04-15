using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static List<TaskItem> tarefas = new List<TaskItem>();

        [HttpGet]
        public IActionResult Get() => Ok(tarefas);

        [HttpPost]
        public IActionResult Post(TaskItem tarefa)
        {
            tarefa.Id = tarefas.Count + 1;
            tarefas.Add(tarefa);
            return Ok(tarefa);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id)
        {
            var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa == null) return NotFound();

            tarefa.Concluida = true;
            return Ok(tarefa);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa == null) return NotFound();

            tarefas.Remove(tarefa);
            return NoContent();
        }
    }
}
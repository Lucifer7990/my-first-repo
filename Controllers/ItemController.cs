
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ItemController : ControllerBase
{
    private readonly IItemService _service;

    public ItemController(IItemService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var item = _service.GetById(id);
        if (item is not null)
        {
            return Ok(item);

        }
        return NotFound();
    }

    [HttpPost]
    public IActionResult Add([FromBody] ItemDTO item)
    {
        var created = _service.Add(item);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

}


using AppAPI.Data;
using AppAPI.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _demoDbContext;

    public ProductController(AppDbContext demoDbContext) => _demoDbContext = demoDbContext;

    [HttpGet]
    public ActionResult<IEnumerable<Product>> Get()
    {
        return _demoDbContext.Products;
    }

    [HttpGet("{id}")]

    public async Task<ActionResult<Product?>> GetById(int id)
    {
        return await _demoDbContext.Products.Where(x => x.Id == id).SingleOrDefaultAsync();
    }

    [HttpPost]
    public async Task<ActionResult> Create(Product product)
    {
        await _demoDbContext.Products.AddAsync(product);
        await _demoDbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut]
    public async Task<ActionResult> Update(Product product)
    {
        _demoDbContext.Products.Update(product);
        await _demoDbContext.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var producGetByIdResult = await GetById(id);
        if (producGetByIdResult.Value is null)
            return NotFound();

        _demoDbContext.Remove(producGetByIdResult.Value);
        await _demoDbContext.SaveChangesAsync();
        return Ok();
    }
 }

<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantProj.Models;

namespace RestaurantProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductGroupsController : ControllerBase
    {
        private readonly RestaurantContext _context;

        public ProductGroupsController(RestaurantContext context)
        {
            _context = context;
        }

        // GET: api/ProductGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductGroup>>> GetProductGroups()
        {
            return await _context.ProductGroups.Include(P => P.Products).ToListAsync();
        }

        // GET: api/ProductGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductGroup>> GetProductGroup(int id)
        {
          
            var product = await _context.ProductGroups.Include(P => P.Products).FirstOrDefaultAsync(P => P.ProductGroupId == id);

            if (product == null)
            {
                return NotFound();
            }
            return product;
        }

        // PUT: api/ProductGroups/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductGroup(int id, ProductGroup productGroup)
        {
            if (id != productGroup.ProductGroupId)
            {
                return BadRequest();
            }

            _context.Entry(productGroup).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductGroupExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ProductGroups
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ProductGroup>> PostProductGroup(ProductGroup productGroup)
        {
          if (_context.ProductGroups == null)
          {
              return Problem("Entity set 'RestaurantContext.ProductGroups'  is null.");
          }
            _context.ProductGroups.Add(productGroup);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProductGroup", new { id = productGroup.ProductGroupId }, productGroup);
        }

        // DELETE: api/ProductGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductGroup(int id)
        {
            if (_context.ProductGroups == null)
            {
                return NotFound();
            }
            var productGroup = await _context.ProductGroups.FindAsync(id);
            if (productGroup == null)
            {
                return NotFound();
            }

            _context.ProductGroups.Remove(productGroup);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductGroupExists(int id)
        {
            return (_context.ProductGroups?.Any(e => e.ProductGroupId == id)).GetValueOrDefault();
        }
    }
}
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantProj.Models;

namespace RestaurantProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductGroupsController : ControllerBase
    {
        private readonly RestaurantContext _context;

        public ProductGroupsController(RestaurantContext context)
        {
            _context = context;
        }

        // GET: api/ProductGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductGroup>>> GetProductGroups()
        {
          if (_context.ProductGroups == null)
          {
              return NotFound();
          }
            return await _context.ProductGroups.ToListAsync();
        }

        // GET: api/ProductGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductGroup>> GetProductGroup(int id)
        {
          if (_context.ProductGroups == null)
          {
              return NotFound();
          }
            var productGroup = await _context.ProductGroups.FindAsync(id);

            if (productGroup == null)
            {
                return NotFound();
            }

            return productGroup;
        }

        // PUT: api/ProductGroups/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductGroup(int id, ProductGroup productGroup)
        {
            if (id != productGroup.ProductGroupId)
            {
                return BadRequest();
            }

            _context.Entry(productGroup).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductGroupExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ProductGroups
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ProductGroup>> PostProductGroup(ProductGroup productGroup)
        {
          if (_context.ProductGroups == null)
          {
              return Problem("Entity set 'RestaurantContext.ProductGroups'  is null.");
          }
            _context.ProductGroups.Add(productGroup);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProductGroup", new { id = productGroup.ProductGroupId }, productGroup);
        }

        // DELETE: api/ProductGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductGroup(int id)
        {
            if (_context.ProductGroups == null)
            {
                return NotFound();
            }
            var productGroup = await _context.ProductGroups.FindAsync(id);
            if (productGroup == null)
            {
                return NotFound();
            }

            _context.ProductGroups.Remove(productGroup);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductGroupExists(int id)
        {
            return (_context.ProductGroups?.Any(e => e.ProductGroupId == id)).GetValueOrDefault();
        }
    }
}
>>>>>>> 30eb422aa16a0a5e4c0c1e02190f7c3e94a5e350

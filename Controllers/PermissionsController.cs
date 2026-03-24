using Microsoft.AspNetCore.Mvc;
using EcommerceAdminAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using EcommerceAdmin.Data;

namespace EcommerceAdminAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionsController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public PermissionsController(EcommerceDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPermissions()
        {
            return Ok(await _context.Permissions.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreatePermission(Permission permission)
        {
            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            return Ok(permission);
        }
    }
}
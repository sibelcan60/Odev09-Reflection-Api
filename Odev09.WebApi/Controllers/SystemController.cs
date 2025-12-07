using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using System;

namespace Odev09.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        // İstenen URL: GET /api/system/attribute-map
        [HttpGet("attribute-map")]
        public IActionResult GetAttributeMap() // Metot ismi ödevdeki gibi düzeltildi
        {
            // 1. Adım: Çalışan projedeki (Assembly) tüm tipleri tara
            var assembly = Assembly.GetExecutingAssembly();

            // 2. Adım: Sadece 'Controller' olan sınıfları bul
            var controllers = assembly.GetTypes()
                .Where(type => typeof(ControllerBase).IsAssignableFrom(type) && !type.IsAbstract && type.Name.EndsWith("Controller"))
                .Select(controllerType => new
                {
                    ControllerName = controllerType.Name,
                    // 3. Adım: Controller içindeki metotları (Action) bul
                    Actions = controllerType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                        .Where(m => !m.IsSpecialName) // get_ set_ gibi sistem metotlarını ele
                        .Select(method => new
                        {
                            MethodName = method.Name,
                            ReturnType = method.ReturnType.Name,
                            // 4. Adım: Metodun üzerindeki [HttpGet], [HttpPost] gibi attribute'ları oku
                            Attributes = method.GetCustomAttributes()
                                .Select(attr => attr.GetType().Name.Replace("Attribute", ""))
                                .ToList()
                        })
                        .ToList()
                })
                .ToList();

            // Sonuç olarak JSON döner
            return Ok(controllers);
        }
    }
}
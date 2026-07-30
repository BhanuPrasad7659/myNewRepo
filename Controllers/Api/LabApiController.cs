using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services.Interfaces;
using CogMediHospitalManagementSystem.Models;
using System.Linq;

namespace CogMediHospitalManagementSystem.Controllers.Api
{
    [ApiController]
    [Route("api/lab")]
    public class LabApiController : ControllerBase
    {
        private readonly IOrderTestLabService _orderTestLabService;
        private readonly IPatientService _patientService;

        public LabApiController(IOrderTestLabService orderTestLabService, IPatientService patientService)
        {
            _orderTestLabService = orderTestLabService;
            _patientService = patientService;
        }

        // GET: api/lab/orders
        [HttpGet("orders")]
        public IActionResult GetLabOrders()
        {
            var orders = _orderTestLabService.GetOrderTestLabs();
            return Ok(orders);
        }

        // GET: api/lab/orders/{id}
        [HttpGet("orders/{id:int}")]
        public IActionResult GetLabOrder(int id)
        {
            var order = _orderTestLabService.GetOrderTestLabs().FirstOrDefault(o => o.LabOrderId == id);
            if (order == null) return NotFound($"Lab order #{id} not found.");
            return Ok(order);
        }

        // GET: api/lab/orders/patient/{patientId}
        [HttpGet("orders/patient/{patientId:int}")]
        public IActionResult GetLabOrdersForPatient(int patientId)
        {
            var orders = _orderTestLabService.GetOrderTestLabsForPatient(patientId);
            return Ok(orders);
        }

        // POST: api/lab/orders
        [HttpPost("orders")]
        public IActionResult CreateLabOrder([FromBody] OrderTestLab order)
        {
            if (order == null || order.PatientId <= 0 || string.IsNullOrEmpty(order.TestName))
            {
                return BadRequest("PatientId and TestName are required.");
            }

            var patient = _patientService.GetPatient(order.PatientId);
            if (patient == null) return NotFound($"Patient #{order.PatientId} not found.");

            var created = _orderTestLabService.CreateOrderTestLab(order);
            return CreatedAtAction(nameof(GetLabOrder), new { id = created.LabOrderId }, created);
        }

        // PUT: api/lab/orders/{id}
        [HttpPut("orders/{id:int}")]
        public IActionResult UpdateLabOrder(int id, [FromBody] OrderTestLab updateDetails)
        {
            var order = _orderTestLabService.GetOrderTestLabs().FirstOrDefault(o => o.LabOrderId == id);
            if (order == null) return NotFound($"Lab order #{id} not found.");

            _orderTestLabService.UpdateOrderTestLabStatus(id, updateDetails.Status, updateDetails.Result ?? "", updateDetails.TechnicianName ?? "");
            var updated = _orderTestLabService.GetOrderTestLabs().FirstOrDefault(o => o.LabOrderId == id);
            return Ok(updated);
        }

        // DELETE: api/lab/orders/{id}
        [HttpDelete("orders/{id:int}")]
        public IActionResult DeleteLabOrder(int id)
        {
            var order = _orderTestLabService.GetOrderTestLabs().FirstOrDefault(o => o.LabOrderId == id);
            if (order == null) return NotFound($"Lab order #{id} not found.");

            _orderTestLabService.DeleteOrderTestLab(id);
            return NoContent();
        }
    }
}

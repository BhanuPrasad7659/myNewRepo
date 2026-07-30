using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services.Interfaces;
using System.Linq;

namespace CogMediHospitalManagementSystem.Controllers.Api
{
    [ApiController]
    [Route("api/home")]
    public class HomeApiController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly IUserService _userService;
        private readonly IAdmissionService _admissionService;
        private readonly IBillingService _billingService;

        public HomeApiController(
            IPatientService patientService,
            IUserService userService,
            IAdmissionService admissionService,
            IBillingService billingService)
        {
            _patientService = patientService;
            _userService = userService;
            _admissionService = admissionService;
            _billingService = billingService;
        }

        // GET: api/home/stats
        [HttpGet("stats")]
        public IActionResult GetHospitalStats()
        {
            var patientsCount = _patientService.GetPatients().Count;
            var activeAdmissions = _admissionService.GetAdmissions().Count(a => a.Status.Equals("ADMITTED", System.StringComparison.OrdinalIgnoreCase));
            var staffCount = _userService.GetUsers().Count;
            var pendingBills = _billingService.GetBillingRecords().Count(b => b.Status.Equals("PENDING", System.StringComparison.OrdinalIgnoreCase));
            var totalEarnings = _billingService.GetBillingRecords().Where(b => b.Status.Equals("PAID", System.StringComparison.OrdinalIgnoreCase)).Sum(b => b.TotalAmount);

            return Ok(new
            {
                TotalPatients = patientsCount,
                ActiveAdmissions = activeAdmissions,
                TotalStaff = staffCount,
                PendingPayments = pendingBills,
                RevenueGenerated = totalEarnings
            });
        }
    }
}

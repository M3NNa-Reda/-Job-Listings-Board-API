using AspDotNetDemo.Filters;
using AspDotNetDemo.Models;
using AspDotNetDemo.Services;
using Microsoft.AspNetCore.Mvc;
namespace AspDotNetDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class JobListingsController : Controller
    {
        private readonly IJobService _jobService;
        public JobListingsController(IJobService jobService)
        {
            _jobService = jobService;
        }
        [HttpGet]
        [Route("/api/jobs")]
        public IActionResult GetAllActive()
        {
            var job=_jobService.GetAllActive();
            return Ok(job);
        }
        [HttpGet]
        [Route("/api/jobs/{id}")]
        public IActionResult GetById(int id)
        {
            var job = _jobService.GetById(id);
            return Ok(job);
        }
        
        [HttpPost]
        [Route("/api/jobs")]
        [ValidateJobFilter]
        public IActionResult Create(JobListing job)
        {
            _jobService.Create(job);
            return Ok(job.Id);
        }
        [HttpPut]
        [Route("/api/jobs/{id}")]
        [ValidateJobFilter]
        public IActionResult Update(int id, JobListing job)
        {
            var existingJob = _jobService.GetById(id);
            if (existingJob == null) return NotFound();

            _jobService.Update(id, job);
            return Ok();
        }
        [HttpDelete]
        [Route("/api/jobs/{id}")]
        public IActionResult Delete(int id)
        {
            var existingJob = _jobService.GetById(id);
            if (existingJob == null) return NotFound();

            _jobService.SoftDelete(id);
            return Ok();
        }
    }
}

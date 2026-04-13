using AspDotNetDemo.Data;
using AspDotNetDemo.Models;

namespace AspDotNetDemo.Services
{

    public class JobService : IJobService
    {
        private readonly AppDbContext _context;

        public JobService(AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<JobListing> GetAllActive()
        {
            return _context.JobListings.Where(x => x.IsActive).ToList();
        }
        public JobListing GetById(int id)
        {
            return _context.JobListings.Find(id);
        }
        public void Create(JobListing job)
        {
            _context.JobListings.Add(job);
            _context.SaveChanges();
        }
        public void Update(int id, JobListing job)
        {
            var existingJob = _context.JobListings.Find(id);
            if (existingJob != null)
            {
                existingJob.Title = job.Title;
                existingJob.Company = job.Company;
                existingJob.Location = job.Location;
                existingJob.Salary = job.Salary;
                existingJob.IsActive = job.IsActive;

                _context.SaveChanges();
            }
        }
        public void SoftDelete(int id)
        {
            var j = _context.JobListings.Find(id);
            j?.IsActive = false;
            _context.SaveChanges();
        }
    }
}

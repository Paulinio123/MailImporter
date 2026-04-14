using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using ChinhDo.Transactions;
using GIP.Core.Services;
using GIP.Core.ViewModels;
//using GIP.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using IOFile = System.IO.File;

namespace GIP.WebApi.TaskService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private const string ProcessedPath = "Processed";

        private readonly IJobService jobService;

        public TaskController(IJobService jobService)
        {
            this.jobService = jobService;
        }

        [HttpGet("process-pdf/limit-{limit}")]
        public async Task<IActionResult> ProcessInputFolderAsync(string path, int limit = 5)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException("Path is not defined.", nameof(path));

            int count = 0;

            TxFileManager mgr = new TxFileManager();

            foreach (var file in Directory.EnumerateFiles(path).Take(limit))
            {
                var contentBytes = await IOFile.ReadAllBytesAsync(file);

                var filename = Path.GetFileName(file);

                var targetFile = Path.Combine(Path.GetDirectoryName(file), ProcessedPath);

                targetFile = Path.Combine(targetFile, Path.GetFileName(file));

                var data = new JobCreateRequest
                {
                    FileName = filename,
                    JobName = filename
                };

                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    await jobService.CreateAsync(data, null, contentBytes)
                        .ConfigureAwait(false);

                    mgr.Move(file, targetFile);

                    scope.Complete();
                }

                count++;
            }

            return Ok(count);
        }

        [HttpGet("process-xml/limit-{limit}")]
        public async Task<IActionResult> ProcessOutputFolderAsync(string path, int limit = 5)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException("Path is not defined.", nameof(path));

            var results = await jobService.ListProcessedAsync();

            foreach (var data in results.Take(limit))
            {
                var filename = $"{path}/{data.FileName}.xml";

                using (var stream = IOFile.Create(filename))
                    await stream.WriteAsync(data.Xml, 0, data.Xml.Length);

                await jobService.FinishAsync(data.Id, new JobFinishRequest
                {
                    Status = JobStatus.Processed
                });
            }

            return Ok();
        }
    }
}

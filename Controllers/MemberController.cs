using API.Data;
using API.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace API.Controllers
{
    
    [Route("api/[controller]")] //This class is decorated with Route and ApiController attributes [controller] is a rote token
    [ApiController]//if u register a service in program.cs u can inject(dependency injection) in any class within the projeect
    public class MemberController(AppDbContext context) : ControllerBase
    {
        [HttpGet] //Http response in json 
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
            var members = await context.Users.ToListAsync();
            return members;
        }//Synchronous - thread that start a task waits untill the task is finished,While waiting, thread is blocked and doesn't do anything else
         //Asynchronius - thread start the task,Then the thread got freed (return to the thread pool),
         //When the task is finised , OS or runtime schedule a callback/continuation on some thread and resume
         //the opertaion/execution/.

        [Authorize] //If it did n't recieve the autenticated request and it return 401 unauthorized
        [HttpGet("{id}")] //route token - the id value is part of the url token
        public async Task<ActionResult<AppUser>> GetMembersById(string id)
        {
            var member = await context.Users.FindAsync(id);
            if (member == null) return NotFound();
            return member;
        }
    }
}

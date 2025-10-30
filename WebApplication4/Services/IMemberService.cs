using System.Collections.Generic;
using WebApplication4.Models;

namespace WebApplication4.Services
{
    public interface IMemberService
    {
        IEnumerable<Member> GetAll();
        Member? GetById(int id);
        Member Create(Member member);
    }
}
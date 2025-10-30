using System.Collections.Generic;
using WebApplication4.Models;

namespace WebApplication4.Repositories
{
    public interface IMemberRepository
    {
        IEnumerable<Member> GetAll();
        Member? GetById(int id);
        Member Add(Member member);
    }
}
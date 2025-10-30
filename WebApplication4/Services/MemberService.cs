using WebApplication4.Models;
using WebApplication4.Repositories;

using System.Collections.Generic;

namespace WebApplication4.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _repo;
        public MemberService(IMemberRepository repo) => _repo = repo;

        public IEnumerable<Member> GetAll() => _repo.GetAll();

        public Member? GetById(int id) => _repo.GetById(id);

        public Member Create(Member member) => _repo.Add(member);
    }
}
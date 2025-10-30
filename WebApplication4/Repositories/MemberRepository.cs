using System.Collections.Generic;
using System.Linq;
using WebApplication4.Models;

namespace WebApplication4.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly List<Member> _members = new();
        private int _nextId = 1;

        public IEnumerable<Member> GetAll() => _members.ToList();

        public Member? GetById(int id) => _members.FirstOrDefault(m => m.Id == id);

        public Member Add(Member member)
        {
            member.Id = _nextId++;
            _members.Add(member);
            return member;
        }
    }
}
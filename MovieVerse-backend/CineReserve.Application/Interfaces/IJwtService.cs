using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineReserve.Domain.Entities;

namespace CineReserve.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}

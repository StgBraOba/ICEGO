using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTos;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> Login(LogInDTO request);
    }
}

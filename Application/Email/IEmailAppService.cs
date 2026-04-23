using Application.Email.Dto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Email
{
    public interface IEmailAppService
    {
        Correo AddEmail(EmailDto email);
        List<Correo> GetAllEmail();
        Correo? GetEmailById(int id);
        bool UpdateEmail(int id, EmailDto email);
        void DeleteEmail(int id);
    }
}

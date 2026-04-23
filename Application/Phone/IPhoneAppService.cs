using Application.Phone.Dto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Phone
{
    public interface IPhoneAppService
    {
        public Telefono AddPhone(PhoneDto phone);
        public List<Telefono> GetAllPhone();
        public Telefono GetPhoneById(int id);
        public void DeletePhone(int id);
        public bool UpdatePhone(int id, PhoneDto phone);
    }
}

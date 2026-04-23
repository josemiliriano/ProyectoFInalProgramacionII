using Application.UsuariosContactos.Dto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Application.UsuariosContactos
{
    public interface IUserAppServices
    {
        Usuario AddUser(UserCreateDto user);

        List<Usuario> GetAllUser();

        Usuario GetUserById(int id);

        bool UpdateUser(int id, UserEditDto user);

        void DeleteUser(int id);

        Usuario? ValidateUser(string email, string password);

    }
}

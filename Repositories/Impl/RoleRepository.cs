using net.Models;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Collections.Generic;

namespace net.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly string? _connStr;

        public RoleRepository(IConfiguration config)
        {
            _connStr = config.GetConnectionString("PostgresConnection");
        }

        public IEnumerable<Permission> GetAllPermissions()
        {
            var list = new List<Permission>();
            using var conn = new NpgsqlConnection(_connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_per, name_per FROM permissions", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Permission
                {
                    Id_Per = reader.GetInt32(0),
                    Name_Per = reader.GetString(1)
                });
            }
            return list;
        }

        
        public IEnumerable<Actions> GetAllActions()
        {
            var list = new List<Actions>();
            using var conn = new NpgsqlConnection(_connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_action, action_name, action_role FROM actions", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Actions
                {
                    Id_Action = reader.GetInt32(0),
                    Action_Name = reader.GetString(1),
                    Action_Role = reader.GetString(2)
                });
            }
            return list;
        }

        public IEnumerable<UserPer> GetUserPermissions(int userId)
        {
            var list = new List<UserPer>();
            using var conn = new NpgsqlConnection(_connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id, id_per, id_user, licensed FROM user_per WHERE id_user = @userId", conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new UserPer
                {
                    Id = reader.GetInt32(0),
                    Id_Per = reader.GetInt32(1),
                    Id_User = reader.GetInt32(2),
                    Licensed = reader.GetBoolean(3)
                });
            }
            return list;
        }

        public IEnumerable<PerAction> GetPermissionActions(int permissionId)
        {
            var list = new List<PerAction>();
            using var conn = new NpgsqlConnection(_connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id, id_per, id_action, licensed FROM per_action WHERE id_per = @perId", conn);
            cmd.Parameters.AddWithValue("@perId", permissionId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PerAction
                {
                    Id = reader.GetInt32(0),
                    Id_Per = reader.GetInt32(1),
                    Id_Action = reader.GetInt32(2),
                    Licensed = reader.GetBoolean(3)
                });
            }
            return list;
        }

        public void UpdateUserPermission(UserPer userPer)
        {
            using var conn = new NpgsqlConnection(_connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "UPDATE user_per SET id_per = @idPer, id_user = @idUser, licensed = @licensed WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", userPer.Id);
            cmd.Parameters.AddWithValue("@idPer", userPer.Id_Per);
            cmd.Parameters.AddWithValue("@idUser", userPer.Id_User);
            cmd.Parameters.AddWithValue("@licensed", userPer.Licensed);
            cmd.ExecuteNonQuery();
        }

        public void UpdatePermissionAction(PerAction perAction)
        {
            using var conn = new NpgsqlConnection(_connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "UPDATE per_action SET id_per = @idPer, id_action = @idAction, licensed = @licensed WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", perAction.Id);
            cmd.Parameters.AddWithValue("@idPer", perAction.Id_Per);
            cmd.Parameters.AddWithValue("@idAction", perAction.Id_Action);
            cmd.Parameters.AddWithValue("@licensed", perAction.Licensed);
            cmd.ExecuteNonQuery();
        }
    }
}
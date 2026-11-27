using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public class GroupRepository
{
    public void AddGroup(Group group)
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "insert into groups(name, max_students, course_id) values(@name, @maxStudents, @courseId)";
        using var command = new NpgsqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", group.Name);
        command.Parameters.AddWithValue("@maxStudents", group.MaxStudents);
        command.Parameters.AddWithValue("@courseId", group.CourseId);

        command.ExecuteNonQuery();
    }

    public void DeleteGroup(int id)
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "delete from groups where id = @id";
        using var command = new NpgsqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public List<Group> GetAllGroups()
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "select id, name, max_students, course_id from groups";
        using var command = new NpgsqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        var groups = new List<Group>();

        while (reader.Read())
        {
            var group = new Group
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                MaxStudents = reader.GetInt32(2),
                CourseId = reader.GetInt32(3)
            };

            groups.Add(group);
        }

        return groups;
    }

    public void UpdateGroup(Group group)
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "update groups set name = @name, max_students = @maxStudents, course_id = @courseId where id = @id";
        using var command = new NpgsqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", group.Name);
        command.Parameters.AddWithValue("@maxStudents", group.MaxStudents);
        command.Parameters.AddWithValue("@courseId", group.CourseId);
        command.Parameters.AddWithValue("@id", group.Id);

        command.ExecuteNonQuery();
    }
}

using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public class CourseRepository
{
    public void AddCourse(Course course)
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "insert into courses(name, duration_weeks, price) values(@name, @durationWeeks, @price)";
        using var command = new NpgsqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", course.Name);
        command.Parameters.AddWithValue("@durationWeeks", course.DurationWeeks);
        command.Parameters.AddWithValue("@price", course.Price);

        command.ExecuteNonQuery();
    }

    public void DeleteCourse(int id)
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "delete from courses where id = @id";
        using var command = new NpgsqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public List<Course> GetAllCourses()
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "select id, name, duration_weeks, price from courses";
        using var command = new NpgsqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        var courses = new List<Course>();

        while (reader.Read())
        {
            var course = new Course
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                DurationWeeks = reader.GetInt32(2),
                Price = reader.GetInt32(3)
            };

            courses.Add(course);
        }

        return courses;
    }

    public void UpdateCourse(Course course)
    {
        using var connection = Database.Connection();
        connection.Open();

        var query = "update courses set name = @name, duration_weeks = @durationWeeks, price = @price where id = @id";
        using var command = new NpgsqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", course.Name);
        command.Parameters.AddWithValue("@durationWeeks", course.DurationWeeks);
        command.Parameters.AddWithValue("@price", course.Price);
        command.Parameters.AddWithValue("@id", course.Id);

        command.ExecuteNonQuery();
    }
}

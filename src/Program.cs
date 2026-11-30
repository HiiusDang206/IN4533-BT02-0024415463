using Npgsql;

var connStr = Environment.GetEnvironmentVariable("EDUHUB_CONN")
    ?? throw new Exception("Thiếu EDUHUB_CONN");
var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId) =>
{
    await using var conn = new NpgsqlConnection(connStr);
    await conn.OpenAsync();

    await using (var check = new NpgsqlCommand("SELECT 1 FROM courses WHERE id = @id", conn))
    {
        check.Parameters.AddWithValue("id", courseId);
        if (await check.ExecuteScalarAsync() is null)
            return Results.NotFound();
    }

    await using var cmd = new NpgsqlCommand(
        "SELECT id, member_id, course_id, status FROM registrations " +
        "WHERE course_id = @courseId ORDER BY id", conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    await using var reader = await cmd.ExecuteReaderAsync();
    var list = new List<RegDto>();
    while (await reader.ReadAsync())
        list.Add(new RegDto(reader.GetInt32(0), reader.GetInt32(1),
                            reader.GetInt32(2), reader.GetString(3)));
    return Results.Ok(list);
});

app.MapPost("/api/v1/courses/{courseId:int}/registrations", async (int courseId, CreateReg body) =>
{
    await using var conn = new NpgsqlConnection(connStr);
    await conn.OpenAsync();

    await using var cmd = new NpgsqlCommand(
        "INSERT INTO registrations (member_id, course_id) VALUES (@m, @c) " +
        "RETURNING id, status", conn);
    cmd.Parameters.AddWithValue("m", body.MemberId);
    cmd.Parameters.AddWithValue("c", courseId);

    try
    {
        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        var dto = new RegDto(reader.GetInt32(0), body.MemberId, courseId, reader.GetString(1));
        return Results.Created($"/api/v1/registrations/{dto.Id}", dto);
    }
    catch (PostgresException ex) when (ex.SqlState == "23505")
    {
        return Results.Json(new
        {
            type = "https://eduhub.example.com/problems/duplicate-registration",
            title = "Duplicate registration",
            status = 409,
            detail = $"Thành viên {body.MemberId} đã đăng ký khoá học {courseId}.",
            instance = $"/api/v1/courses/{courseId}/registrations"
        }, statusCode: 409, contentType: "application/problem+json");
    }
    catch (PostgresException ex) when (ex.SqlState == "23503")
    {
        return Results.NotFound();
    }
});

app.Run();

record CreateReg(int MemberId);
record RegDto(int Id, int MemberId, int CourseId, string Status);
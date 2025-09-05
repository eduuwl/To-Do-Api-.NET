namespace TodoApi.DTOs;

public record TodoCreateDto(string Title, DateTime? DueDate, int? Priority);
public record TodoUpdateDto(string Title, bool IsDone, DateTime? DueDate, int? Priority);
public record TodoReadDto(int Id, string Title, bool IsDone, DateTime? DueDate, int? Priority);

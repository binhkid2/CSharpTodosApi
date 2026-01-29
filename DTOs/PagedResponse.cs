namespace TodosApi.DTOs;

public record PagedResponse<T>(
    List<T> Content,
    long TotalElements,
    int TotalPages,
    int Size,
    int Number,
    bool First,
    bool Last,
    int NumberOfElements,
    bool Empty
);

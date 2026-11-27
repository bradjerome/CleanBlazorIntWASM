using System.Text.Json;
using System.Text.Json.Serialization;
using CleanBlazor.Shared.DTOs;

namespace CleanBlazor.Shared;

/// <summary>Source-generated JSON metadata so Refit can (de)serialize DTOs in the trimmed WebAssembly client. Add each new DTO here.</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(TodoItemDTO))]
[JsonSerializable(typeof(List<TodoItemDTO>))]
[JsonSerializable(typeof(CreateTodoDTO))]
[JsonSerializable(typeof(CategoryDTO))]
[JsonSerializable(typeof(List<CategoryDTO>))]
[JsonSerializable(typeof(ApiProblemDTO))]
[JsonSerializable(typeof(ClientLogDTO))]
[JsonSerializable(typeof(UserDTO))]
[JsonSerializable(typeof(List<UserDTO>))]
[JsonSerializable(typeof(LoginDTO))]
public partial class AppJsonContext : JsonSerializerContext;


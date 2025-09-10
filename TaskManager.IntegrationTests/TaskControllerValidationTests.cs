using FluentAssertions;
using System.Net;
using System.Text;
using TaskManager.CrossCutting.DTO;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskManager.IntegrationTests
{
    public class TaskControllerValidationTests : BaseIntegrationTest
    {
        public TaskControllerValidationTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Theory]
        [InlineData("", "Description", "user123")] // Empty title
        [InlineData("Title", "Description", "")] // Empty userId
        public async Task CreateTask_WithInvalidRequiredFields_ShouldReturnBadRequest(string title, string description, string userId)
        {
            // Arrange
            var createRequest = new CreateTaskRequest(title ?? "", description ?? "", DateTime.UtcNow.AddDays(7), userId ?? "");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await Client.PostAsync("/api/task", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateTask_WithPastDueDate_ShouldStillCreateTask()
        {
            // Arrange
            var createRequest = new CreateTaskRequest("Past Due Task", "This task is due in the past", DateTime.UtcNow.AddDays(-1), "user123");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await Client.PostAsync("/api/task", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            createdTask.Should().NotBeNull();
            createdTask!.DueDate.Should().Be(createRequest.DueDate);
        }

        [Fact]
        public async Task CreateTask_WithVeryLongTitle_ShouldCreateTask()
        {
            // Arrange
            var longTitle = new string('A', 200); // 200 characters
            var createRequest = new CreateTaskRequest(longTitle, "Test Description", DateTime.UtcNow.AddDays(7), "user123");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await Client.PostAsync("/api/task", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            createdTask.Should().NotBeNull();
            createdTask!.Title.Should().Be(longTitle);
        }

        [Fact]
        public async Task CreateTask_WithVeryLongDescription_ShouldCreateTask()
        {
            // Arrange
            var longDescription = new string('B', 1000); // 1000 characters
            var createRequest = new CreateTaskRequest("Test Title", longDescription, DateTime.UtcNow.AddDays(7), "user123");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await Client.PostAsync("/api/task", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            createdTask.Should().NotBeNull();
            createdTask!.Description.Should().Be(longDescription);
        }

        [Fact]
        public async Task CreateTask_WithSpecialCharacters_ShouldCreateTask()
        {
            // Arrange
            var createRequest = new CreateTaskRequest("Task with special chars: @#$%^&*()_+-=[]{}|;':\",./<>?", "Description with special chars: @#$%^&*()_+-=[]{}|;':\",./<>?", DateTime.UtcNow.AddDays(7), "user@domain.com");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await Client.PostAsync("/api/task", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            createdTask.Should().NotBeNull();
            createdTask!.Title.Should().Be(createRequest.Title);
            createdTask.Description.Should().Be(createRequest.Description);
            createdTask.UserId.Should().Be(createRequest.UserId);
        }

        [Fact]
        public async Task CreateTask_WithUnicodeCharacters_ShouldCreateTask()
        {
            // Arrange
            var createRequest = new CreateTaskRequest("Tarefa com acentos: ção, ão, ões", "Descrição com caracteres especiais: áéíóú, àèìòù, âêîôû", DateTime.UtcNow.AddDays(7), "usuário123");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await Client.PostAsync("/api/task", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            createdTask.Should().NotBeNull();
            createdTask!.Title.Should().Be(createRequest.Title);
            createdTask.Description.Should().Be(createRequest.Description);
            createdTask.UserId.Should().Be(createRequest.UserId);
        }

        [Fact]
        public async Task CompleteTask_AlreadyCompleted_ShouldReturnTask()
        {
            // Arrange
            var userId = "user123";
            
            // Create a test task
            var createRequest = new CreateTaskRequest("Test Task", "Test Description", DateTime.UtcNow.AddDays(7), userId);

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var createResponse = await Client.PostAsync("/api/task", content);
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(await createResponse.Content.ReadAsStringAsync());

            // Complete the task first time
            await Client.PutAsync($"/api/task/{createdTask!.Id}/complete", null);

            // Act - Complete the task again
            var response = await Client.PutAsync($"/api/task/{createdTask.Id}/complete", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var completedTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            completedTask.Should().NotBeNull();
            completedTask!.IsCompleted.Should().BeTrue();
        }

        [Fact]
        public async Task GetUserTasks_WithDifferentUsers_ShouldReturnOnlyUserTasks()
        {
            // Arrange
            var user1 = "user1";
            var user2 = "user2";
            
            // Create tasks for user1
            var task1 = new CreateTaskRequest("User1 Task 1", "Description 1", DateTime.UtcNow.AddDays(1), user1);

            var task2 = new CreateTaskRequest("User1 Task 2", "Description 2", DateTime.UtcNow.AddDays(2), user1);

            // Create task for user2
            var task3 = new CreateTaskRequest("User2 Task 1", "Description 3", DateTime.UtcNow.AddDays(3), user2);

            // Create all tasks
            var tasks = new[] { task1, task2, task3 };
            foreach (var task in tasks)
            {
                var json = JsonConvert.SerializeObject(task);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await Client.PostAsync("/api/task", content);
            }

            // Act - Get tasks for user1
            var response = await Client.GetAsync($"/api/task/{user1}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var userTasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            
            userTasks.Should().NotBeNull();
            userTasks!.Count.Should().Be(2);
            userTasks.All(t => t.UserId == user1).Should().BeTrue();
            userTasks.Any(t => t.Title == "User2 Task 1").Should().BeFalse();
        }
    }
}

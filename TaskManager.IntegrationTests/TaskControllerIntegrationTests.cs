using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text;
using TaskManager.CrossCutting.DTO;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskManager.IntegrationTests
{
    public class TaskControllerIntegrationTests : BaseIntegrationTest
    {
        public TaskControllerIntegrationTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateTask_WithValidData_ShouldReturnCreatedTask()
        {
            // Arrange
            await ClearDatabaseAsync();
            var createRequest = new CreateTaskRequest("Test Task", "Test Description", DateTime.UtcNow.AddDays(7), "user123");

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
            createdTask.IsCompleted.Should().BeFalse();
            createdTask.Id.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task CreateTask_WithInvalidData_ShouldReturnBadRequest()
        {
            // Arrange
            var createRequest = new CreateTaskRequest("", "Test Description", DateTime.UtcNow.AddDays(7), "user123");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await Client.PostAsync("/api/task", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetUserTasks_WithValidUserId_ShouldReturnUserTasks()
        {
            // Arrange
            await ClearDatabaseAsync();
            var userId = "user123";
            
            // Create a test task first
            var createRequest = new CreateTaskRequest("Test Task 1", "Test Description 1", DateTime.UtcNow.AddDays(7), userId);

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await Client.PostAsync("/api/task", content);

            // Act
            var response = await Client.GetAsync($"/api/task/{userId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var tasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            
            tasks.Should().NotBeNull();
            tasks!.Count.Should().Be(1);
            tasks[0].Title.Should().Be("Test Task 1");
            tasks[0].UserId.Should().Be(userId);
        }

        [Fact]
        public async Task GetUserTasks_WithNonExistentUserId_ShouldReturnEmptyList()
        {
            // Arrange
            var userId = "nonexistent";

            // Act
            var response = await Client.GetAsync($"/api/task/{userId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var tasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            
            tasks.Should().NotBeNull();
            tasks!.Count.Should().Be(0);
        }

        [Fact]
        public async Task GetTaskById_WithValidId_ShouldReturnTask()
        {
            // Arrange
            await ClearDatabaseAsync();
            var userId = "user123";
            
            // Create a test task first
            var createRequest = new CreateTaskRequest("Test Task", "Test Description", DateTime.UtcNow.AddDays(7), userId);

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var createResponse = await Client.PostAsync("/api/task", content);
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(await createResponse.Content.ReadAsStringAsync());

            // Act
            var response = await Client.GetAsync($"/api/task/task/{createdTask!.Id}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var task = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            task.Should().NotBeNull();
            task!.Id.Should().Be(createdTask.Id);
            task.Title.Should().Be("Test Task");
        }

        [Fact]
        public async Task GetTaskById_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var invalidId = 999;

            // Act
            var response = await Client.GetAsync($"/api/task/task/{invalidId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task CompleteTask_WithValidId_ShouldMarkTaskAsCompleted()
        {
            // Arrange
            await ClearDatabaseAsync();
            var userId = "user123";
            
            // Create a test task first
            var createRequest = new CreateTaskRequest("Test Task", "Test Description", DateTime.UtcNow.AddDays(7), userId);

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var createResponse = await Client.PostAsync("/api/task", content);
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(await createResponse.Content.ReadAsStringAsync());

            // Act
            var response = await Client.PutAsync($"/api/task/{createdTask!.Id}/complete", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var completedTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            
            completedTask.Should().NotBeNull();
            completedTask!.Id.Should().Be(createdTask.Id);
            completedTask.IsCompleted.Should().BeTrue();
        }

        [Fact]
        public async Task CompleteTask_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var invalidId = 999;

            // Act
            var response = await Client.PutAsync($"/api/task/{invalidId}/complete", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DeleteTask_WithValidId_ShouldDeleteTask()
        {
            // Arrange
            await ClearDatabaseAsync();
            var userId = "user123";
            
            // Create a test task first
            var createRequest = new CreateTaskRequest("Test Task", "Test Description", DateTime.UtcNow.AddDays(7), userId);

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var createResponse = await Client.PostAsync("/api/task", content);
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(await createResponse.Content.ReadAsStringAsync());

            // Act
            var response = await Client.DeleteAsync($"/api/task/{createdTask!.Id}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
            
            // Verify task is deleted
            var getResponse = await Client.GetAsync($"/api/task/task/{createdTask.Id}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DeleteTask_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var invalidId = 999;

            // Act
            var response = await Client.DeleteAsync($"/api/task/{invalidId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task CreateMultipleTasks_ShouldReturnAllTasksForUser()
        {
            // Arrange
            await ClearDatabaseAsync();
            var userId = "user123";
            
            // Create multiple tasks
            var tasks = new[]
            {
                new CreateTaskRequest("Task 1", "Description 1", DateTime.UtcNow.AddDays(1), userId),
                new CreateTaskRequest("Task 2", "Description 2", DateTime.UtcNow.AddDays(2), userId),
                new CreateTaskRequest("Task 3", "Description 3", DateTime.UtcNow.AddDays(3), userId)
            };

            foreach (var task in tasks)
            {
                var json = JsonConvert.SerializeObject(task);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await Client.PostAsync("/api/task", content);
            }

            // Act
            var response = await Client.GetAsync($"/api/task/{userId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var userTasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            
            userTasks.Should().NotBeNull();
            userTasks!.Count.Should().Be(3);
            userTasks.All(t => t.UserId == userId).Should().BeTrue();
        }
    }
}

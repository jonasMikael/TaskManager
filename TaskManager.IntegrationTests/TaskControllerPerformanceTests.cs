using FluentAssertions;
using System.Diagnostics;
using System.Net;
using System.Text;
using TaskManager.CrossCutting.DTO;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskManager.IntegrationTests
{
    public class TaskControllerPerformanceTests : BaseIntegrationTest
    {
        public TaskControllerPerformanceTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateTask_ShouldCompleteWithinReasonableTime()
        {
            // Arrange
            var createRequest = new CreateTaskRequest("Performance Test Task", "Testing response time", DateTime.UtcNow.AddDays(7), "perfuser");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var stopwatch = Stopwatch.StartNew();
            var response = await Client.PostAsync("/api/task", content);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(1000); // Should complete within 1 second
        }

        [Fact]
        public async Task GetUserTasks_WithManyTasks_ShouldCompleteWithinReasonableTime()
        {
            // Arrange
            var userId = "perfuser";
            var taskCount = 100;

            // Create many tasks
            var tasks = new List<Task>();
            for (int i = 0; i < taskCount; i++)
            {
                var createRequest = new CreateTaskRequest($"Task {i}", $"Description {i}", DateTime.UtcNow.AddDays(i), userId);

                var json = JsonConvert.SerializeObject(createRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                tasks.Add(Client.PostAsync("/api/task", content));
            }

            await Task.WhenAll(tasks);

            // Act
            var stopwatch = Stopwatch.StartNew();
            var response = await Client.GetAsync($"/api/task/{userId}");
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000); // Should complete within 2 seconds

            var responseContent = await response.Content.ReadAsStringAsync();
            var userTasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            userTasks!.Count.Should().Be(taskCount);
        }

        [Fact]
        public async Task ConcurrentTaskCreation_ShouldHandleMultipleRequests()
        {
            // Arrange
            var userId = "concurrentuser";
            var concurrentRequests = 10;
            var tasks = new List<Task<HttpResponseMessage>>();

            // Act
            for (int i = 0; i < concurrentRequests; i++)
            {
                var createRequest = new CreateTaskRequest($"Concurrent Task {i}", $"Description {i}", DateTime.UtcNow.AddDays(i), userId);

                var json = JsonConvert.SerializeObject(createRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                tasks.Add(Client.PostAsync("/api/task", content));
            }

            var responses = await Task.WhenAll(tasks);

            // Assert
            responses.All(r => r.StatusCode == HttpStatusCode.Created).Should().BeTrue();

            // Verify all tasks were created
            var getResponse = await Client.GetAsync($"/api/task/{userId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseContent = await getResponse.Content.ReadAsStringAsync();
            var userTasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            userTasks!.Count.Should().Be(concurrentRequests);
        }

        [Fact]
        public async Task ConcurrentTaskCompletion_ShouldHandleMultipleRequests()
        {
            // Arrange
            var userId = "concurrentuser";
            var taskCount = 5;

            // Create tasks first
            var createdTasks = new List<TaskTO>();
            for (int i = 0; i < taskCount; i++)
            {
                var createRequest = new CreateTaskRequest($"Task {i}", $"Description {i}", DateTime.UtcNow.AddDays(i), userId);

                var json = JsonConvert.SerializeObject(createRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await Client.PostAsync("/api/task", content);
                var createdTask = JsonConvert.DeserializeObject<TaskTO>(await response.Content.ReadAsStringAsync());
                createdTasks.Add(createdTask!);
            }

            // Act - Complete all tasks concurrently
            var completeTasks = createdTasks.Select(task => 
                Client.PutAsync($"/api/task/{task.Id}/complete", null)).ToArray();
            var responses = await Task.WhenAll(completeTasks);

            // Assert
            responses.All(r => r.StatusCode == HttpStatusCode.OK).Should().BeTrue();

            // Verify all tasks are completed
            var getResponse = await Client.GetAsync($"/api/task/{userId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseContent = await getResponse.Content.ReadAsStringAsync();
            var userTasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            userTasks!.All(t => t.IsCompleted).Should().BeTrue();
        }

        [Fact]
        public async Task ConcurrentTaskDeletion_ShouldHandleMultipleRequests()
        {
            // Arrange
            var userId = "concurrentuser";
            var taskCount = 5;

            // Create tasks first
            var createdTasks = new List<TaskTO>();
            for (int i = 0; i < taskCount; i++)
            {
                var createRequest = new CreateTaskRequest($"Task {i}", $"Description {i}", DateTime.UtcNow.AddDays(i), userId);

                var json = JsonConvert.SerializeObject(createRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await Client.PostAsync("/api/task", content);
                var createdTask = JsonConvert.DeserializeObject<TaskTO>(await response.Content.ReadAsStringAsync());
                createdTasks.Add(createdTask!);
            }

            // Act - Delete all tasks concurrently
            var deleteTasks = createdTasks.Select(task => 
                Client.DeleteAsync($"/api/task/{task.Id}")).ToArray();
            var responses = await Task.WhenAll(deleteTasks);

            // Assert
            responses.All(r => r.StatusCode == HttpStatusCode.NoContent).Should().BeTrue();

            // Verify all tasks are deleted
            var getResponse = await Client.GetAsync($"/api/task/{userId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseContent = await getResponse.Content.ReadAsStringAsync();
            var userTasks = JsonConvert.DeserializeObject<List<TaskTO>>(responseContent);
            userTasks!.Count.Should().Be(0);
        }

        [Fact]
        public async Task MixedOperations_ShouldHandleConcurrentReadWriteOperations()
        {
            // Arrange
            var userId = "mixeduser";
            var operationCount = 20;

            // Act - Mix of create, read, update, delete operations
            var operations = new List<Task<HttpResponseMessage>>();

            for (int i = 0; i < operationCount; i++)
            {
                switch (i % 4)
                {
                    case 0: // Create
                        var createRequest = new CreateTaskRequest($"Mixed Task {i}", $"Description {i}", DateTime.UtcNow.AddDays(i), userId);
                        var json = JsonConvert.SerializeObject(createRequest);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        operations.Add(Client.PostAsync("/api/task", content));
                        break;

                    case 1: // Read user tasks
                        operations.Add(Client.GetAsync($"/api/task/{userId}"));
                        break;

                    case 2: // Read specific task (if exists)
                        operations.Add(Client.GetAsync($"/api/task/task/{i}"));
                        break;

                    case 3: // Complete task (if exists)
                        operations.Add(Client.PutAsync($"/api/task/{i}/complete", null));
                        break;
                }
            }

            var responses = await Task.WhenAll(operations);

            // Assert
            // Most operations should succeed (some might fail due to non-existent IDs, which is expected)
            var successCount = responses.Count(r => r.IsSuccessStatusCode);
            successCount.Should().BeGreaterOrEqualTo(operationCount / 2); // At least half should succeed
        }

        [Fact]
        public async Task LargeTaskDescription_ShouldHandleLargeData()
        {
            // Arrange
            var largeDescription = new string('X', 1000); // 1KB description (within limit)
            var createRequest = new CreateTaskRequest("Large Description Task", largeDescription, DateTime.UtcNow.AddDays(7), "largeuser");

            var json = JsonConvert.SerializeObject(createRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var stopwatch = Stopwatch.StartNew();
            var response = await Client.PostAsync("/api/task", content);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000); // Should handle large data within 2 seconds

            var responseContent = await response.Content.ReadAsStringAsync();
            var createdTask = JsonConvert.DeserializeObject<TaskTO>(responseContent);
            createdTask!.Description.Should().Be(largeDescription);
        }
    }
}

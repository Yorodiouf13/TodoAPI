using MongoDB.Driver;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService
    {
        private readonly IMongoCollection<Todo> _todos;

        public TodoService()
        {
            var client = new MongoClient("mongodb://localhost:27017");

            var database = client.GetDatabase("TodoDB");

            _todos = database.GetCollection<Todo>("Todos");
        }

        public List<Todo> Get() =>
            _todos.Find(todo => true).ToList();

        public Todo Get(string id) =>
            _todos.Find(todo => todo.Id == id).FirstOrDefault();

        public Todo Create(Todo todo)
        {
            _todos.InsertOne(todo);
            return todo;
        }

        public void Update(string id, Todo todo) =>
            _todos.ReplaceOne(t => t.Id == id, todo);

        public void Delete(string id) =>
            _todos.DeleteOne(todo => todo.Id == id);
    }
}
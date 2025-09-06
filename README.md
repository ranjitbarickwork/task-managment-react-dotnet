# Task Management System

A full-stack task management application built with ASP.NET Core + GraphQL backend, React frontend using Adobe React Spectrum, and containerized with Docker.

## Features

- ✅ Create new tasks with title and description
- ✅ Toggle task status between Pending and Completed
- ✅ View all tasks organized by status
- ✅ Real-time updates using GraphQL
- ✅ Modern UI with Adobe React Spectrum
- ✅ Fully containerized with Docker

## Tech Stack

### Backend
- **ASP.NET Core 8.0** - Web framework
- **GraphQL (HotChocolate)** - API query language
- **Entity Framework Core** - ORM
- **SQL Server** - Database

### Frontend
- **React 18** - UI framework
- **Adobe React Spectrum** - Component library
- **Relay** - GraphQL client
- **Nginx** - Web server (production)

### Infrastructure
- **Docker & Docker Compose** - Containerization
- **SQL Server 2022** - Database server

## Project Structure

```
task-management/
├── backend/
│   ├── Models/
│   │   └── Task.cs
│   ├── Data/
│   │   └── TaskContext.cs
│   ├── GraphQL/
│   │   ├── Query.cs
│   │   └── Mutation.cs
│   ├── Program.cs
│   ├── TaskManagement.csproj
│   ├── appsettings.json
│   └── Dockerfile
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   │   ├── TaskManager.js
│   │   │   ├── CreateTaskForm.js
│   │   │   ├── TaskList.js
│   │   │   └── TaskItem.js
│   │   ├── App.js
│   │   ├── RelayEnvironment.js
│   │   └── schema.graphql
│   ├── package.json
│   ├── nginx.conf
│   └── Dockerfile
└── docker-compose.yml
```

## Getting Started

### Prerequisites
- Docker Desktop installed
- Git

### Quick Start

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd task-management
   ```

2. **Create the project structure**
   ```bash
   mkdir -p backend/Models backend/Data backend/GraphQL
   mkdir -p frontend/src/components
   ```

3. **Copy the files** from the artifacts above into their respective directories

4. **Start the application**
   ```bash
   docker-compose up --build
   ```

5. **Access the application**
   - Frontend: http://localhost:3000
   - Backend GraphQL Playground: http://localhost:5000/graphql

### Development Setup

If you want to run the services individually for development:

#### Backend
```bash
cd backend
dotnet restore
dotnet run
```

#### Frontend
```bash
cd frontend
npm install
npm start
```

## GraphQL Schema

### Queries
- `allTasks`: Get all tasks
- `taskById(id: Int!)`: Get a specific task by ID

### Mutations
- `createTask(input: CreateTaskInput!)`: Create a new task
- `updateTaskStatus(input: UpdateTaskStatusInput!)`: Update task status
- `deleteTask(id: Int!)`: Delete a task

### Types
```graphql
type Task {
  id: ID!
  title: String!
  description: String!
  status: TaskStatus!
  createdAt: DateTime!
  updatedAt: DateTime!
}

enum TaskStatus {
  PENDING
  COMPLETED
}
```

## Usage

1. **Creating Tasks**: Use the form at the top to create new tasks with a title and optional description
2. **Managing Tasks**: Tasks are automatically organized into "Pending" and "Completed" sections
3. **Status Updates**: Click the "Mark Complete" or "Mark Pending" buttons to toggle task status
4. **Real-time Updates**: The UI automatically refreshes when tasks are created or updated

## API Examples

### Create a Task
```graphql
mutation {
  createTask(input: {
    title: "Complete project documentation"
    description: "Write comprehensive README and API docs"
  }) {
    id
    title
    status
  }
}
```

### Update Task Status
```graphql
mutation {
  updateTaskStatus(input: {
    id: 1
    status: COMPLETED
  }) {
    id
    status
    updatedAt
  }
}
```

### Get All Tasks
```graphql
query {
  allTasks {
    id
    title
    description
    status
    createdAt
    updatedAt
  }
}
```

## Docker Services

- **taskdb**: SQL Server 2022 Express (Port: 1433)
- **backend**: ASP.NET Core API (Port: 5000)
- **frontend**: React app served by Nginx (Port: 3000)

## Environment Variables

### Backend
- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `ConnectionStrings__DefaultConnection`: Database connection string

### Database
- `SA_PASSWORD`: SQL Server SA password
- `ACCEPT_EULA`: Accept SQL Server license (Y)

## Troubleshooting

1. **Database Connection Issues**: Ensure SQL Server container is healthy before backend starts
2. **CORS Issues**: Backend is configured to allow requests from localhost:3000
3. **GraphQL Schema**: If using Relay, ensure schema.graphql is up to date

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test locally with Docker
5. Submit a pull request

## License

This project is licensed under the MIT License.
# EnterpriseContextAgent

A Proof of Concept (PoC) for a microservices-oriented architecture for contextual analysis, RAG (Retrieval-Augmented Generation), and task automation using AI Agents.

## Technology Stack

*   **Framework**: .NET 8 (C# 12)
*   **AI Orchestration**: Microsoft Semantic Kernel
*   **Vector Database**: Qdrant (Docker)
*   **API**: ASP.NET Core Web API
*   **Architecture**: Clean Architecture (Core, Infrastructure, Application, API)

## Project Structure

*   `src/EnterpriseContextAgent.Core`: Domain Entities, Interfaces.
*   `src/EnterpriseContextAgent.Application`: Use Cases, CQRS (MediatR), DTOs.
*   `src/EnterpriseContextAgent.Infrastructure`: Implementation of Interfaces (AI, Persistence).
*   `src/EnterpriseContextAgent.API`: Controllers, Configuration.

## Prerequisites

*   .NET 8 SDK
*   Docker Desktop (for Qdrant)
*   OpenAI or Azure OpenAI API Key

## Setup

1.  **Start Qdrant**:
    ```bash
    docker-compose up -d
    ```

2.  **Configure AI Service**:
    Update `src/EnterpriseContextAgent.API/appsettings.json` with your OpenAI/Azure OpenAI credentials.
    ```json
    "AI": {
      "DeploymentName": "gpt-4",
      "Endpoint": "https://YOUR_AZURE_OPENAI_ENDPOINT.openai.azure.com/",
      "ApiKey": "YOUR_API_KEY",
      "ModelId": "gpt-4"
    }
    ```

3.  **Build and Run**:
    ```bash
    dotnet build
    dotnet run --project src/EnterpriseContextAgent.API
    ```

4.  **Explore API**:
    Navigate to `http://localhost:5000/swagger` (or the port shown in the console) to use the Swagger UI.

## Features

*   **Document Ingestion**: Upload text documents to be vectorized and stored in Qdrant.
*   **Chat with Docs**: Ask questions about the uploaded documents using RAG.
*   **Agent Task Execution**: Give natural language goals to an AI Agent (e.g., "Write a file with the current time").

## Architecture Details

The solution follows Clean Architecture principles:
*   **Core** contains the domain model and abstractions.
*   **Application** contains the business logic and orchestrates the flow using MediatR.
*   **Infrastructure** implements the abstractions (Semantic Kernel, Qdrant).
*   **API** exposes the functionality via HTTP endpoints.

Dependency Injection is used throughout the solution.
Global Exception Handling is implemented for robust error management.

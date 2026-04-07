// dotnet add package Azure.AI.Projects --version 2.0.0-beta.2
using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.AI.Extensions.OpenAI;
using Azure.Identity;
using OpenAI.Responses;

#pragma warning disable OPENAI001

const string projectEndpoint = "https://content-agent-flow.services.ai.azure.com/api/projects/prj-content-agent-flow";
const string modelDeploymentName = "<your-model-deployment-name>";
const string agentName = "<your-agent-name>";

// Connect to your project using the endpoint from your project page
// The AzureCliCredential will use your logged-in Azure CLI identity, make sure to run `az login` first
AIProjectClient projectClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());

// Create your agent
PromptAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a storytelling agent. You craft engaging one-line stories based on user prompts and context.",
};

// Creates an agent or bumps the existing agent version if parameters have changed
AgentVersion agentVersion = projectClient.Agents.CreateAgentVersion(
    agentName: agentName,
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion.Id}, name: {agentVersion.Name}, version: {agentVersion.Version})");

// To automatically store history, we can optionally create a conversation to use with the agent:
ProjectConversation conversation = projectClient.OpenAI.Conversations.CreateProjectConversation();
ProjectResponsesClient responseClient 
    = projectClient.OpenAI.GetProjectResponsesClientForAgent(new(name: agentVersion.Name, version: agentVersion.Version), conversation.Id);
// Use the agent to generate a response
ResponseResult response = responseClient.CreateResponse("Hello! Tell me a joke.");

Console.WriteLine(response.GetOutputText());

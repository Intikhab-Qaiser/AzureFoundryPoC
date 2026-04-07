/**
 * Run this model in .NET 10
 * > dotnet run <this-script-path>.cs
 */

#:package Azure.AI.Inference@*-*
#:package Azure.Core@*

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Azure;
using Azure.AI.Inference;
using Azure.Core;

var endpoint = new Uri("https://content-agent-flow.services.ai.azure.com/models");
var credential = new AzureKeyCredential(Environment.GetEnvironmentVariable("AZURE_AI_API_KEY"));

var client = new ChatCompletionsClient(endpoint, credential);

var messages = new List<ChatRequestMessage>
{
    new ChatRequestUserMessage(new ChatMessageContentItem[]
    {
        new ChatMessageTextContentItem("INSERT_INPUT_HERE"),
    }),
};

while (true)
{
    var options = new ChatCompletionsOptions();
    
    // Set model name
    options.Model = "gpt-oss-120b";

    foreach (var message in messages)
    {
        options.Messages.Add(message);
    }


    var response = await client.CompleteAsync(options);
    var result = response.Value;

    if (result.FinishReason == CompletionsFinishReason.ToolCalls)
    {
        Console.WriteLine("Tool calls:");
        
        // Add assistant message with tool calls
        var assistantMessage = new ChatRequestAssistantMessage(result.Content ?? "");
        foreach (var toolCall in result.ToolCalls ?? [])
        {
            assistantMessage.ToolCalls.Add(toolCall);
        }
        messages.Add(assistantMessage);
        
        foreach (var toolCall in result.ToolCalls ?? [])
        {
            Console.WriteLine($"  {toolCall.Function.Name}: {toolCall.Function.Arguments}");
            
            string toolResult = toolCall.Function.Name switch
            {
                _ => throw new NotImplementedException($"Tool '{toolCall.Function.Name}' is not implemented.")
            };

            messages.Add(new ChatRequestToolMessage(toolResult, toolCall.Id));
        }
    }
    else
    {
        Console.WriteLine($"[Model Response] {result.Content}");
        break;
    }
}